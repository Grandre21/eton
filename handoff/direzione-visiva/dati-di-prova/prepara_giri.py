"""Prepara la copia di prova: configurazione locale e utenti finti sul SOLO Supabase locale."""
import json, pathlib, secrets, subprocess, urllib.request

st = json.loads(subprocess.run(["supabase", "--workdir", "G:/Sviluppo/Eton", "status", "-o", "json"],
                               capture_output=True, text=True, encoding="utf-8").stdout)
API, ANON = st["API_URL"], st["ANON_KEY"]
assert API.startswith(("http://127.0.0.1:", "http://localhost:"))
W = pathlib.Path("G:/Sviluppo/Eton/.unita/prova-locale/wwwroot/appsettings.Development.json")
W.write_text(json.dumps({"Supabase": {"Url": API, "AnonKey": ANON}}, indent=2), encoding="utf-8")
utenti = {"api": API}
for n in ("rosa", "dario"):
    c = {"email": f"giro-{n}@example.com", "password": secrets.token_urlsafe(16)}
    r = urllib.request.Request(API + "/auth/v1/signup", json.dumps({**c, "data": {"full_name": n.capitalize()}}).encode(),
                               method="POST", headers={"apikey": ANON, "Content-Type": "application/json"})
    with urllib.request.urlopen(r, timeout=20) as x:
        c["id"] = json.loads(x.read())["user"]["id"]
    utenti[n] = c
    print(n, c["id"])
pathlib.Path(__file__).with_name("utenti-prova.json").write_text(json.dumps(utenti, indent=1), encoding="utf-8")
