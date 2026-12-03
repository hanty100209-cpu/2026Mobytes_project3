import array
import json
import math
import subprocess
import wave
from pathlib import Path

ROOT = Path(__file__).resolve().parent
SOURCE = ROOT.parent / 'Defeat_Original_Candidates_2026-12-01' / 'whomp_whomp_original.mp3'
RATE = 48000

def decode(path, filters=None):
    command = ['ffmpeg', '-v', 'error', '-i', str(path)]
    if filters:
        command += ['-af', filters]
    command += ['-ac', '1', '-ar', str(RATE), '-f', 'f32le', '-']
    return array.array('f', subprocess.check_output(command))

original = decode(SOURCE)
previous = decode(ROOT / 'defeat_smooth_v1.mp3')
# Remove 30 ms from the existing pause, preserving the two original notes.
dry = original[:int(.290 * RATE)] + original[int(.320 * RATE):]
third = decode(SOURCE, 'atrim=start=0.35:end=0.88,asetpts=PTS-STARTPTS,'
                      'rubberband=tempo=1.325:pitch=0.8408964153,'
                      'afade=t=in:st=0:d=0.012,afade=t=out:st=0.26:d=0.14')
third_start = int(.830 * RATE)
body_frames = max(len(dry), third_start + len(third))
mix = array.array('f', [0.0]) * (body_frames + int(.16 * RATE))
for i, sample in enumerate(dry):
    mix[i] += sample
for i, sample in enumerate(third):
    mix[third_start + i] += sample * .72

# Add a quiet, damped room release across the three notes.
delays = [int(RATE * seconds) for seconds in (.0297, .0371, .0437, .0533)]
buffers = [[0.0] * delay for delay in delays]
lows = [0.0] * len(delays)
for i in range(len(mix)):
    sample = mix[i]
    reflection = 0.0
    for j, delay in enumerate(delays):
        index = i % delay
        tap = buffers[j][index]
        lows[j] = .62 * lows[j] + .38 * tap
        buffers[j][index] = sample + .46 * lows[j]
        reflection += tap * .25
    attack = math.sin(min(1.0, i / (.008 * RATE)) * math.pi / 2) ** 2
    release = math.sin(min(1.0, (len(mix)-1-i) / (.12 * RATE)) * math.pi / 2) ** 2
    mix[i] = (sample + .16 * reflection) * attack * release

def rms(samples):
    return math.sqrt(sum(x*x for x in samples) / len(samples))

reference_frames = int(.80 * RATE)
gain = rms(previous[:reference_frames]) / rms(mix[:reference_frames]) * 10**(-6/20)
pcm = array.array('h', (round(max(-1, min(1, x * gain)) * 32767) for x in mix))
wav_path = ROOT / 'defeat_three_notes_quiet_v2.wav'
mp3_path = ROOT / 'defeat_three_notes_quiet_v2.mp3'
with wave.open(str(wav_path), 'wb') as output:
    output.setnchannels(1)
    output.setsampwidth(2)
    output.setframerate(RATE)
    output.writeframes(pcm.tobytes())
subprocess.run(['ffmpeg', '-v', 'error', '-y', '-i', str(wav_path),
                '-codec:a', 'libmp3lame', '-b:a', '320k', '-write_xing', '1', str(mp3_path)], check=True)
decoded = decode(mp3_path)
report = {
    'input': str(SOURCE), 'output': str(mp3_path), 'notes': 3,
    'duration_seconds': len(decoded)/RATE,
    'first_800ms_change_db': 20*math.log10(rms(decoded[:reference_frames])/rms(previous[:reference_frames])),
    'decoded_peak_dbfs': 20*math.log10(max(abs(x) for x in decoded)),
    'third_note_start_seconds': third_start/RATE,
    'third_note_pitch_change_semitones': -3,
    'third_note_relative_gain': .72,
    'final_10ms_rms_dbfs': 20*math.log10(max(rms(decoded[-480:]), 1e-12)),
}
(ROOT / 'defeat_v2_details.json').write_text(json.dumps(report, indent=2), encoding='utf-8')
print(json.dumps(report, indent=2))
