# No Name

Hobby-Handyspiel: Action-RPG im Comic-Stil, Hochformat, mit einer Hand spielbar. Gespielt wird im Browser (Safari auf dem iPhone, als Symbol auf dem Home-Bildschirm).

- Spieldesign: [docs/GDD.md](docs/GDD.md)
- Alle Artefakte: [docs/Artefakte.md](docs/Artefakte.md)
- Spielwerte (Balancing): `data/balance.json`, Zahlen dürfen dort direkt geändert werden

## Spielen
Die aktuelle Version läuft automatisch auf GitHub Pages (Link im Repo unter „Deployments“). Auf dem iPhone: Link in Safari öffnen → Teilen → „Zum Home-Bildschirm“. Immer über das Symbol spielen, dann bleibt der Spielstand sicher erhalten.

## Entwickeln
- Engine: Unity 6 (Ordner `unity/`), Web-Version im Ordner `web/`
- Tests: `tools/unity_tests.sh` · Bauen: `tools/unity_build.sh` · danach `web/` committen und pushen
- Der alte Godot-Stand liegt noch im Repo, wird aber nicht mehr veröffentlicht
- Tests: `tools/run_tests.sh`
