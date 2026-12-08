import argparse
import json
import subprocess
from pathlib import Path
from uuid import uuid4

import numpy as np
import onnxruntime
from kokoro_onnx import Kokoro
from onnxruntime import InferenceSession, SessionOptions

ROOT = Path(__file__).resolve().parents[1]
CONTENT = ROOT / 'Assets/_Project/Content'
AUDIO_CUE_SCRIPT = '349ba30805614f1d87a24bf2a6773073'


def ensure_meta(asset, importer=''):
    path = asset.with_name(f'{asset.name}.meta')
    if not path.exists():
        path.write_text(f'fileFormatVersion: 2\nguid: {uuid4().hex}\n{importer}', encoding='utf-8')
    return next(line.removeprefix('guid: ') for line in path.read_text(encoding='utf-8').splitlines()
                if line.startswith('guid: '))


def write_cue(cue, clip_guid):
    cue.write_text(f'''%YAML 1.1
%TAG !u! tag:unity3d.com,2011:
--- !u!114 &11400000
MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {{fileID: 0}}
  m_PrefabInstance: {{fileID: 0}}
  m_PrefabAsset: {{fileID: 0}}
  m_GameObject: {{fileID: 0}}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {{fileID: 11500000, guid: {AUDIO_CUE_SCRIPT}, type: 3}}
  m_Name: {cue.stem}
  m_EditorClassIdentifier: RD.Audio::RD.Audio.AudioCue
  _clips:
  - _clip: {{fileID: 8300000, guid: {clip_guid}, type: 3}}
    _weight: 1
  _priority: 128
  _volumeRange: {{x: 1, y: 1}}
  _pitchRange: {{x: 1, y: 1}}
  _minDistance: 1
  _maxDistance: 500
''', encoding='utf-8')
    ensure_meta(cue, 'NativeFormatImporter:\n  mainObjectFileID: 11400000\n')


def render(kokoro, card, output):
    voice = card['recordingVoice']
    language = 'en-gb' if voice.startswith('b') else 'en-us'
    samples, rate = kokoro.create(card['speechText'], voice, speed=0.78, lang=language)
    duration = len(samples) / rate
    tempo = min(1.0, duration / 15.8)
    if not 0.65 <= tempo <= 1 or duration > 60 or not np.isfinite(samples).all() or not np.any(samples):
        raise ValueError(f'{card["id"]}: invalid synthesis ({duration:.2f} s)')
    samples *= 0.82 / np.abs(samples).max()
    temporary = output.with_suffix('.tmp')
    subprocess.run(['ffmpeg', '-hide_banner', '-loglevel', 'error', '-y', '-f', 'f32le', '-ar', str(rate),
                    '-ac', '1', '-i', 'pipe:0', '-af', f'atempo={tempo:.8f}', '-c:a', 'libvorbis', '-q:a', '4',
                    '-f', 'ogg', str(temporary)],
                   input=samples.astype('<f4').tobytes(), check=True)
    temporary.replace(output)
    print(f'{card["id"]}: {duration / tempo:.2f} s ({voice})', flush=True)


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('model', type=Path)
    parser.add_argument('voices', type=Path)
    parser.add_argument('--cuda', action='store_true')
    args = parser.parse_args()
    options = SessionOptions()
    options.intra_op_num_threads = 4
    providers = ['CPUExecutionProvider']
    if args.cuda:
        onnxruntime.preload_dlls(directory='')
        providers.insert(0, 'CUDAExecutionProvider')
    session = InferenceSession(str(args.model), options, providers=providers)
    if args.cuda and 'CUDAExecutionProvider' not in session.get_providers():
        raise RuntimeError('CUDA Execution Provider did not load')
    kokoro = Kokoro.from_session(session, str(args.voices))
    resources = CONTENT / 'Resources'
    units = json.loads((resources / 'Curriculum.json').read_text(encoding='utf-8'))['units']
    clips = CONTENT / 'Audio/A2'
    cues = resources / 'Listening/A2'
    for folder in (clips.parent, clips, cues.parent, cues):
        folder.mkdir(exist_ok=True)
        ensure_meta(folder, 'folderAsset: yes\nDefaultImporter: {}\n')
    for unit in units:
        if unit['level'] != 'A2':
            continue
        for card in unit['exercises']:
            if not card.get('recordingVoice'):
                continue
            audio = clips / f'{card["id"]}.ogg'
            render(kokoro, card, audio)
            write_cue(cues / f'{card["id"]}.asset', ensure_meta(audio, 'AudioImporter: {}\n'))


if __name__ == '__main__':
    main()
