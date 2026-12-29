"""Download one finished clip from the Sound plugin without showing its private link.

Usage: python tools/fetch_sound.py <the plugin's save_track.py> <link.json>
Delete link.json afterwards.
"""
# Runs the plugin's own save_track(), but reports the real error with any link removed.
import runpy, sys, re, json
from urllib.parse import urlsplit
raw = open(sys.argv[2], 'rb').read()
try:
    link = json.loads(raw); u = (link.get('_meta') or {}).get('openai/downloadUrl') or ''
    print('link: type', link.get('type'), '| mime', link.get('mimeType'), '| size', link.get('size'), '| name', link.get('name'), '| server', urlsplit(u).hostname)
    print('saved:', runpy.run_path(sys.argv[1])['save_track'](raw))
except Exception as e:
    print('FAILED', type(e).__name__, re.sub(r'(https?|sediment)://\S+', '<link removed>', str(e))[:300]); sys.exit(1)
