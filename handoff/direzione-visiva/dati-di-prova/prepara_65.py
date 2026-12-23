"""Utenti finti per la prova della 65 (intervista), sul SOLO Supabase locale. Spazio personale vuoto e nome vero.
Uso: python prepara_65.py <cartella dove scrivere utenti-prova-65.json>"""
import json, pathlib, secrets, subprocess, sys, urllib.request

st = json.loads(subprocess.run(["supabase", "--workdir", "G:/Sviluppo/Eton", "status", "-o", "json"],
                               capture_output=True, text=True, encoding="utf-8").stdout)
API, ANON = st["API_URL"], st["ANON_KEY"]
assert API.startswith(("http://127.0.0.1:", "http://localhost:"))
utenti = {"api": API}
for n, nome in (("a", "Anna Prova"), ("b", "Bruno Prova"), ("c", "Carla Prova")):
    c = {"email": f"prova65-{n}@example.com", "password": secrets.token_urlsafe(16)}
    r = urllib.request.Request(API + "/auth/v1/signup", json.dumps({**c, "data": {"full_name": nome}}).encode(),
                               method="POST", headers={"apikey": ANON, "Content-Type": "application/json"})
    with urllib.request.urlopen(r, timeout=20) as x:
        c["id"] = json.loads(x.read())["user"]["id"]
    utenti[n] = c
    print(n, c["id"])
(pathlib.Path(sys.argv[1]) / "utenti-prova-65.json").write_text(json.dumps(utenti, indent=1), encoding="utf-8")
