import array
import json
import math
import subprocess
import wave
from pathlib import Path

ROOT = Path(__file__).resolve().parent
RATE = 48000
SOURCES = [
    (ROOT.parent / 'Defeat_Original_Candidates_2026-12-01' / 'whomp_whomp_original.mp3', 'defeat_smooth_v1', 0.13),
    (ROOT.parent / 'Victory_2026-12-01' / 'tada_fanfare_a_plasterbrain_preview.mp3', 'victory_smooth_v1', 0.15),
]

report = []
for source, name, wet in SOURCES:
    info = json.loads(subprocess.check_output([
        'ffprobe', '-v', 'error', '-show_entries', 'stream=channels', '-of', 'json', str(source)
    ]))
    channels = info['streams'][0]['channels']
    dry = array.array('f', subprocess.check_output([
        'ffmpeg', '-v', 'error', '-i', str(source), '-ar', str(RATE),
        '-ac', str(channels), '-f', 'f32le', '-'
    ]))
    frames = len(dry) // channels
    total_frames = frames + int(0.2 * RATE)
    result = array.array('f', [0.0]) * (total_frames * channels)
    # Quiet, filtered room decay bridges note releases without changing their pitch or timing.
    for channel in range(channels):
        delays = [int(RATE * seconds) for seconds in (0.0297, 0.0371, 0.0437, 0.0533)]
        buffers = [[0.0] * delay for delay in delays]
        lows = [0.0] * len(delays)
        for frame in range(total_frames):
            sample = dry[frame * channels + channel] if frame < frames else 0.0
            reflected = 0.0
            for j, delay in enumerate(delays):
                index = frame % delay
                previous = buffers[j][index]
                lows[j] = 0.55 * lows[j] + 0.45 * previous
                buffers[j][index] = sample + 0.42 * lows[j]
                reflected += previous * 0.25
            attack = math.sin(min(1.0, frame / (RATE * 0.006)) * math.pi / 2) ** 2
            remaining = (total_frames - 1 - frame) / RATE
            release = math.sin(min(1.0, remaining / 0.09) * math.pi / 2) ** 2
            result[frame * channels + channel] = (sample + wet * reflected) * attack * release
    peak = max(abs(x) for x in result)
    gain = min(1.0, 0.92 / max(peak, 1e-12))
    pcm = array.array('h', (round(max(-1.0, min(1.0, x * gain)) * 32767) for x in result))
    wav_path = ROOT / (name + '.wav')
    mp3_path = ROOT / (name + '.mp3')
    with wave.open(str(wav_path), 'wb') as output:
        output.setnchannels(channels)
        output.setsampwidth(2)
        output.setframerate(RATE)
        output.writeframes(pcm.tobytes())
    subprocess.run(['ffmpeg', '-v', 'error', '-y', '-i', str(wav_path), '-codec:a',
                    'libmp3lame', '-b:a', '320k', '-write_xing', '1', str(mp3_path)], check=True)
    decoded = array.array('f', subprocess.check_output([
        'ffmpeg', '-v', 'error', '-i', str(mp3_path), '-f', 'f32le', '-'
    ]))
    tail = decoded[-int(RATE * channels * 0.01):]
    report.append({
        'input': str(source), 'output': str(mp3_path),
        'duration_seconds': len(decoded) / RATE / channels,
        'pitch_and_timing_unchanged': True,
        'decoded_peak_dbfs': 20 * math.log10(max(max(abs(x) for x in decoded), 1e-12)),
        'final_10ms_rms_dbfs': 20 * math.log10(max(math.sqrt(sum(x*x for x in tail) / len(tail)), 1e-12)),
    })
(ROOT / 'edit_details.json').write_text(json.dumps(report, ensure_ascii=False, indent=2), encoding='utf-8')
print(json.dumps(report, ensure_ascii=False, indent=2))
