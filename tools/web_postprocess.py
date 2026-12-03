#!/usr/bin/env python3
"""Nach dem Web-Export: sorgt dafür, dass das iPhone immer die neueste Version lädt.

- index.pck bekommt eine Versionsnummer in der Adresse (umgeht den 10-Minuten-Zwischenspeicher von GitHub Pages)
- version.txt enthält die aktuelle Version; ist die geladene Seite veraltet, lädt sie sich einmal neu
Aufruf: python3 tools/web_postprocess.py build/web <version>
"""
import pathlib
import sys

out = pathlib.Path(sys.argv[1])
version = sys.argv[2]
html_path = out / "index.html"
html = html_path.read_text(encoding="utf-8")

marker = '"executable":"index"'
assert marker in html, "GODOT_CONFIG nicht gefunden"
html = html.replace(marker, marker + ',"mainPack":"index.pck?v=' + version + '"', 1)

check = (
    "<script>window.NONAME_BUILD=" + repr(version) + ";"
    "fetch('version.txt?t='+Date.now(),{cache:'no-store'}).then(function(r){return r.text()})"
    ".then(function(v){v=v.trim();if(v&&v!==window.NONAME_BUILD&&sessionStorage.getItem('nn_reload')!==v){"
    "sessionStorage.setItem('nn_reload',v);location.replace(location.pathname+'?u='+v);}}).catch(function(){});"
    "</script>"
)
html = html.replace("</head>", check + "\n</head>", 1)
html_path.write_text(html, encoding="utf-8")
(out / "version.txt").write_text(version + "\n", encoding="utf-8")
print("Version", version, "eingetragen")
