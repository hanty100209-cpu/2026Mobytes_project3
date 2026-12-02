import array
import json
import math
import subprocess
import wave
from pathlib import Path

ROOT = Path(__file__).resolve().parent
SOURCE = ROOT.parent/'Victory_2026-12-01'/'tada_fanfare_a_plasterbrain_preview.mp3'
RATE, CHANNELS = 48000, 2

def decode(path, filters=None):
    command = ['ffmpeg','-v','error','-i',str(path)]
    if filters:
        command += ['-af',filters]
    command += ['-ar',str(RATE),'-ac',str(CHANNELS),'-f','f32le','-']
    return array.array('f',subprocess.check_output(command))

reference = decode(ROOT/'victory_smooth_v1.mp3')
mix = array.array('f',[0.0])*round(2.0*RATE*CHANNELS)
sections = [
    # Extend the first note into the second, rather than filling the gap with echo.
    (0.0,.19,0.0,.24,.006,.05,.86),
    (.19,1.12,.19,None,.05,.10,1.0),
    # Spread the recorded release over a longer interval, preserving its pitch.
    (1.02,1.7167708333,1.02,.98,.10,.16,1.0),
]
for section_id,(start,end,placement,target,attack_time,release_time,level) in enumerate(sections):
    filters = f'atrim=start={start}:end={end},asetpts=PTS-STARTPTS'
    if target:
        filters += f',rubberband=tempo={(end-start)/target}:pitch=1'
    filters += ',equalizer=f=3000:t=q:w=0.8:g=-1.5'
    samples = decode(SOURCE,filters)
    count = len(samples)//CHANNELS
    offset = round(placement*RATE)
    for frame in range(count):
        attack = math.sin(min(1.0,frame/(attack_time*RATE))*math.pi/2)
        release = math.sin(min(1.0,(count-1-frame)/(release_time*RATE))*math.pi/2)
        gain = attack*release*level
        if section_id == 0:
            # Retain more of the first note's body during the transition.
            t = frame/RATE
            gain *= 1.0+.55*min(1.0,max(0.0,(t-.12)/.06))
        for channel in range(CHANNELS):
            destination = (offset+frame)*CHANNELS+channel
            if destination < len(mix):
                mix[destination] += samples[frame*CHANNELS+channel]*gain

def rms(samples):
    return math.sqrt(sum(x*x for x in samples)/len(samples))

body = round(.8*RATE*CHANNELS)
gain = min(rms(reference[:body])/rms(mix[:body]),.9/max(abs(x) for x in mix))
pcm = array.array('h',(round(max(-1,min(1,x*gain))*32767) for x in mix))
wav = ROOT/'victory_connected_v2.wav'
mp3 = ROOT/'victory_connected_v2.mp3'
with wave.open(str(wav),'wb') as output:
    output.setnchannels(CHANNELS)
    output.setsampwidth(2)
    output.setframerate(RATE)
    output.writeframes(pcm.tobytes())
subprocess.run(['ffmpeg','-v','error','-y','-i',str(wav),'-codec:a','libmp3lame',
                '-b:a','320k','-write_xing','1',str(mp3)],check=True)
result = decode(mp3)
report = {
    'input':str(SOURCE),'output':str(mp3),'duration_seconds':len(result)/RATE/CHANNELS,
    'pitch_unchanged':True,'additional_echo':False,
    'main_body_volume_change_db':20*math.log10(rms(result[:body])/rms(reference[:body])),
    'peak_dbfs':20*math.log10(max(abs(x) for x in result)),
    'last_10ms_rms_dbfs':20*math.log10(max(rms(result[-960:]),1e-12)),
}
(ROOT/'victory_connected_v2_details.json').write_text(json.dumps(report,indent=2),encoding='utf-8')
print(json.dumps(report,indent=2))
