import array
import json
import math
import subprocess
import wave
from pathlib import Path

ROOT = Path(__file__).resolve().parent
SOURCE = Path(r'C:\Users\USER\Downloads\sfxmint-trumpet-fanfare-13.wav')
RATE, CHANNELS = 48000, 2

def decode(filters=None):
    command = ['ffmpeg', '-v', 'error', '-i', str(SOURCE)]
    if filters:
        command += ['-af', filters]
    command += ['-ar', str(RATE), '-ac', str(CHANNELS), '-f', 'f32le', '-']
    return array.array('f', subprocess.check_output(command))

original = decode()
frames = int(1.2 * RATE)
mix = array.array('f', [0.0]) * (frames * CHANNELS)
# Lengthen each short articulation at its existing pitch, then overlap its release
# with the following note. The final note retains its recorded natural decay.
notes = [(0.0, .17, 0.0, .215), (.17, .30, .155, .175),
         (.30, .47, .285, .215), (.47, 1.185374, .45, None)]
for start, end, placement, length in notes:
    filters = f'atrim=start={start}:end={end},asetpts=PTS-STARTPTS'
    if length:
        filters += f',rubberband=tempo={(end-start)/length}:pitch=1'
    filters += ',equalizer=f=2800:t=q:w=0.7:g=-1.5,lowpass=f=11000'
    note = decode(filters)
    note_frames = len(note)//CHANNELS
    offset = round(placement * RATE)
    for frame in range(note_frames):
        attack = math.sin(min(1.0, frame/(.006*RATE))*math.pi/2)**2
        release = math.sin(min(1.0, (note_frames-1-frame)/(.028*RATE))*math.pi/2)**2
        for channel in range(CHANNELS):
            target = (offset+frame)*CHANNELS+channel
            if target < len(mix):
                mix[target] += note[frame*CHANNELS+channel] * attack * release

for frame in range(frames):
    release = math.sin(min(1.0, (frames-1-frame)/(.11*RATE))*math.pi/2)**2
    for channel in range(CHANNELS):
        mix[frame*CHANNELS+channel] *= release

def rms(samples):
    return math.sqrt(sum(x*x for x in samples)/len(samples))

body = int(.7*RATE*CHANNELS)
gain = min(rms(original[:body])/rms(mix[:body]), .90/max(abs(x) for x in mix))
pcm = array.array('h', (round(max(-1,min(1,x*gain))*32767) for x in mix))
wav = ROOT / 'wave_start_natural_v2.wav'
mp3 = ROOT / 'wave_start_natural_v2.mp3'
with wave.open(str(wav),'wb') as output:
    output.setnchannels(CHANNELS)
    output.setsampwidth(2)
    output.setframerate(RATE)
    output.writeframes(pcm.tobytes())
subprocess.run(['ffmpeg','-v','error','-y','-i',str(wav),'-codec:a','libmp3lame',
                '-b:a','320k','-write_xing','1',str(mp3)],check=True)
result = array.array('f',subprocess.check_output([
    'ffmpeg','-v','error','-i',str(mp3),'-ar',str(RATE),'-ac',str(CHANNELS),'-f','f32le','-'
]))
details = {
    'source': str(SOURCE), 'output': str(mp3), 'duration_seconds': len(result)/RATE/CHANNELS,
    'pitch_unchanged': True, 'added_reverb': False,
    'main_cue_loudness_change_db': 20*math.log10(rms(result[:body])/rms(original[:body])),
    'peak_dbfs': 20*math.log10(max(abs(x) for x in result)),
    'final_10ms_rms_dbfs': 20*math.log10(max(rms(result[-960:]),1e-12)),
}
(ROOT/'wave_start_natural_v2_details.json').write_text(json.dumps(details,indent=2),encoding='utf-8')
print(json.dumps(details,indent=2))
