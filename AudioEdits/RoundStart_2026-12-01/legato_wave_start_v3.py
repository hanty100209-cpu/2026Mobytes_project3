import array
import json
import math
import subprocess
import wave
from pathlib import Path

ROOT = Path(__file__).resolve().parent
SOURCE = Path(r'C:\Users\USER\Downloads\sfxmint-trumpet-fanfare-13.wav')
RATE, CHANNELS = 48000, 2

def decode(path, filters=None):
    command = ['ffmpeg','-v','error','-i',str(path)]
    if filters:
        command += ['-af', filters]
    command += ['-ar',str(RATE),'-ac',str(CHANNELS),'-f','f32le','-']
    return array.array('f', subprocess.check_output(command))

def rms(a):
    return math.sqrt(sum(x*x for x in a)/len(a))

# Use only each short note's voiced body. Stretching the original release also
# stretched its dropout; these overlapping voiced bodies remove that dropout.
specs = [(.020,.115,0.000,.195), (.190,.260,.150,.175),
         (.325,.400,.280,.215), (.490,1.185374,.450,None)]
renders = []
for start,end,placement,target_duration in specs:
    filters = f'atrim=start={start}:end={end},asetpts=PTS-STARTPTS'
    if target_duration is not None:
        filters += f',rubberband=tempo={(end-start)/target_duration}:pitch=1,apad,atrim=duration={target_duration}'
    filters += ',equalizer=f=2800:t=q:w=0.7:g=-1.5,lowpass=f=11000'
    samples = decode(SOURCE,filters)
    renders.append((round(placement*RATE),samples))

frames = round(1.2*RATE)
mix = array.array('f',[0.0])*(frames*CHANNELS)
for j,(offset,samples) in enumerate(renders):
    count = len(samples)//CHANNELS
    incoming = (renders[j-1][0]+len(renders[j-1][1])//CHANNELS-offset) if j else round(.008*RATE)
    outgoing = (offset+count-renders[j+1][0]) if j+1<len(renders) else 0
    for i in range(count):
        envelope = 1.0
        if incoming>0 and i<incoming:
            envelope *= math.sin(i/incoming*math.pi/2)
        if outgoing>0 and i>=count-outgoing:
            envelope *= math.cos((i-(count-outgoing))/outgoing*math.pi/2)
        if j==len(renders)-1:
            envelope *= math.sin(min(1.0,(count-1-i)/(.12*RATE))*math.pi/2)**2
        for c in range(CHANNELS):
            at = (offset+i)*CHANNELS+c
            if at<len(mix):
                mix[at] += samples[i*CHANNELS+c]*envelope

original = decode(SOURCE)
body = round(.7*RATE)*CHANNELS
gain = min(rms(original[:body])/rms(mix[:body]),.90/max(abs(x) for x in mix))
pcm = array.array('h',(round(max(-1,min(1,x*gain))*32767) for x in mix))
wav = ROOT/'wave_start_connected_v3.wav'
mp3 = ROOT/'wave_start_connected_v3.mp3'
with wave.open(str(wav),'wb') as output:
    output.setnchannels(CHANNELS)
    output.setsampwidth(2)
    output.setframerate(RATE)
    output.writeframes(pcm.tobytes())
subprocess.run(['ffmpeg','-v','error','-y','-i',str(wav),'-codec:a','libmp3lame',
                '-b:a','320k','-write_xing','1',str(mp3)],check=True)
result = decode(mp3)
previous = decode(ROOT/'wave_start_natural_v2.mp3')
continuity = []
for start,end in [(.12,.20),(.25,.34),(.40,.50)]:
    begin,finish = round(start*RATE)*CHANNELS,round(end*RATE)*CHANNELS
    continuity.append({'region_seconds':[start,end],
        'previous_rms_dbfs':20*math.log10(max(rms(previous[begin:finish]),1e-12)),
        'new_rms_dbfs':20*math.log10(max(rms(result[begin:finish]),1e-12))})
details = {'source':str(SOURCE),'output':str(mp3),'duration_seconds':len(result)/RATE/CHANNELS,
    'note_pitch_unchanged':True,'crossfades_ms':[45,45,45],
    'main_cue_loudness_change_db':20*math.log10(rms(result[:body])/rms(original[:body])),
    'peak_dbfs':20*math.log10(max(abs(x) for x in result)),
    'last_10ms_rms_dbfs':20*math.log10(max(rms(result[-960:]),1e-12)),
    'transition_measurements':continuity}
(ROOT/'wave_start_connected_v3_details.json').write_text(json.dumps(details,indent=2),encoding='utf-8')
print(json.dumps(details,indent=2))
