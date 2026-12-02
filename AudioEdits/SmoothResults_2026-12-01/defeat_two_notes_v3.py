import array
import json
import math
import subprocess
import wave
from pathlib import Path

ROOT = Path(__file__).resolve().parent
SOURCE = ROOT.parent/'Defeat_Original_Candidates_2026-12-01'/'whomp_whomp_original.mp3'
RATE = 48000

def decode(path, filters=None):
    command = ['ffmpeg','-v','error','-i',str(path)]
    if filters:
        command += ['-af',filters]
    command += ['-ar',str(RATE),'-ac','1','-f','f32le','-']
    return array.array('f',subprocess.check_output(command))

original = decode(SOURCE)
reference = decode(ROOT/'defeat_three_notes_quiet_v2.mp3')
first = original[:round(.30*RATE)]
# Retain two articulations only; the second original note has a longer release.
second = decode(SOURCE,'atrim=start=0.35:end=0.895,asetpts=PTS-STARTPTS,'
                      'rubberband=tempo=0.6488095238:pitch=1,'
                      'afade=t=in:st=0:d=0.008,afade=t=out:st=0.58:d=0.26')
second_start = round(.30*RATE)
length = max(len(first),second_start+len(second))+round(.16*RATE)
mix = array.array('f',[0.0])*length
for i,x in enumerate(first):
    mix[i] += x*math.sin(min(1.0,i/(.008*RATE))*math.pi/2)**2
for i,x in enumerate(second):
    mix[second_start+i] += x

# A small damped room tail smooths the ending without introducing another note.
delays = [round(t*RATE) for t in (.031,.043,.059,.071)]
buffers = [[0.0]*delay for delay in delays]
lows = [0.0]*4
for i in range(length):
    sample = mix[i]
    reflected = 0.0
    for j,delay in enumerate(delays):
        slot = i%delay
        tap = buffers[j][slot]
        lows[j] = .6*lows[j]+.4*tap
        buffers[j][slot] = sample+.42*lows[j]
        reflected += .25*tap
    release = math.sin(min(1.0,(length-1-i)/(.14*RATE))*math.pi/2)**2
    mix[i] = (sample+.12*reflected)*release

def rms(a):
    return math.sqrt(sum(x*x for x in a)/len(a))

window = round(.25*RATE)
gain = rms(reference[:window])/rms(mix[:window])
pcm = array.array('h',(round(max(-1,min(1,x*gain))*32767) for x in mix))
wav = ROOT/'defeat_two_notes_long_tail_v3.wav'
mp3 = ROOT/'defeat_two_notes_long_tail_v3.mp3'
with wave.open(str(wav),'wb') as output:
    output.setnchannels(1)
    output.setsampwidth(2)
    output.setframerate(RATE)
    output.writeframes(pcm.tobytes())
subprocess.run(['ffmpeg','-v','error','-y','-i',str(wav),'-codec:a','libmp3lame',
                '-b:a','320k','-write_xing','1',str(mp3)],check=True)
result = decode(mp3)
details = {
    'output':str(mp3),'notes':2,'duration_seconds':len(result)/RATE,
    'second_note_start_seconds':second_start/RATE,
    'second_note_duration_seconds':len(second)/RATE,
    'pitch_unchanged':True,
    'first_note_volume_change_from_quiet_v2_db':20*math.log10(rms(result[:window])/rms(reference[:window])),
    'peak_dbfs':20*math.log10(max(abs(x) for x in result)),
    'last_10ms_rms_dbfs':20*math.log10(max(rms(result[-480:]),1e-12))
}
(ROOT/'defeat_two_notes_v3_details.json').write_text(json.dumps(details,indent=2),encoding='utf-8')
print(json.dumps(details,indent=2))
