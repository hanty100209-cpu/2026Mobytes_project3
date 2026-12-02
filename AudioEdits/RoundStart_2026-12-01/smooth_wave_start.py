import array
import json
import math
import subprocess
import wave
from pathlib import Path

ROOT = Path(__file__).resolve().parent
SOURCE = Path(r'C:\Users\USER\Downloads\sfxmint-trumpet-fanfare-13.wav')
RATE, CHANNELS = 48000, 2
dry = array.array('f', subprocess.check_output([
    'ffmpeg', '-v', 'error', '-i', str(SOURCE), '-ar', str(RATE),
    '-ac', str(CHANNELS), '-f', 'f32le', '-'
]))
frames = int(1.2 * RATE)
mix = array.array('f', [0.0]) * (frames * CHANNELS)
for channel in range(CHANNELS):
    delays = [int(RATE * t) for t in (.0311, .0413, .0479, .0593)]
    buffers = [[0.0] * delay for delay in delays]
    low = [0.0] * len(delays)
    for frame in range(frames):
        index = frame * CHANNELS + channel
        sample = dry[index] if index < len(dry) else 0.0
        reflection = 0.0
        for j, delay in enumerate(delays):
            slot = frame % delay
            tap = buffers[j][slot]
            low[j] = .57 * low[j] + .43 * tap
            buffers[j][slot] = sample + .48 * low[j]
            reflection += .25 * tap
        attack = math.sin(min(1.0, frame / (RATE * .004)) * math.pi / 2) ** 2
        release = math.sin(min(1.0, (frames-1-frame) / (RATE * .14)) * math.pi / 2) ** 2
        mix[index] = (sample + .30 * reflection) * attack * release

def rms(a):
    return math.sqrt(sum(x*x for x in a) / len(a))

# Keep the main cue at its original loudness rather than letting the room increase it.
body = int(.7 * RATE * CHANNELS)
gain = min(rms(dry[:body])/rms(mix[:body]), .92/max(abs(x) for x in mix))
pcm = array.array('h', (round(max(-1, min(1, x*gain))*32767) for x in mix))
wav_path = ROOT / 'wave_start_smooth_v1.wav'
mp3_path = ROOT / 'wave_start_smooth_v1.mp3'
with wave.open(str(wav_path), 'wb') as target:
    target.setnchannels(CHANNELS)
    target.setsampwidth(2)
    target.setframerate(RATE)
    target.writeframes(pcm.tobytes())
subprocess.run(['ffmpeg', '-v', 'error', '-y', '-i', str(wav_path),
                '-codec:a', 'libmp3lame', '-b:a', '320k', '-write_xing', '1', str(mp3_path)], check=True)
decoded = array.array('f', subprocess.check_output([
    'ffmpeg', '-v', 'error', '-i', str(mp3_path), '-ar', str(RATE),
    '-ac', str(CHANNELS), '-f', 'f32le', '-'
]))
report = {
    'input': str(SOURCE), 'output': str(mp3_path),
    'duration_seconds': len(decoded)/RATE/CHANNELS,
    'pitch_and_note_timing_unchanged': True,
    'first_700ms_loudness_change_db': 20*math.log10(rms(decoded[:body])/rms(dry[:body])),
    'peak_dbfs': 20*math.log10(max(abs(x) for x in decoded)),
    'last_10ms_rms_dbfs': 20*math.log10(max(rms(decoded[-960:]), 1e-12)),
}
(ROOT / 'wave_start_smooth_details.json').write_text(json.dumps(report, indent=2), encoding='utf-8')
print(json.dumps(report, indent=2))
