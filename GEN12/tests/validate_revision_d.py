from pathlib import Path
import json, hashlib
r=Path(__file__).resolve().parents[1]
t=r/'tests'
for path,expected in json.loads((t/'revision_c_baseline_hashes.json').read_text()).items():
    assert hashlib.sha256((r/path).read_bytes()).hexdigest()==expected,path
original=json.loads((t/'player_response_fixture.json').read_text())
expected=json.loads((t/'player_response_expected.json').read_text())
assert original.keys()==expected.keys()
assert original['data'].keys()==expected['data'].keys()
changed=removed=0
for k,x in original['data'].items():
    y=expected['data'][k]
    a=x['_props']['ConflictingItems'];b=y['_props']['ConflictingItems']
    if a!=b:
        changed+=1;removed+=len(a)-len(b)
    y['_props']['ConflictingItems']=a
    assert x==y,k
assert original==expected
assert (changed,removed)==(7,27),(changed,removed)
assert json.loads((r/'source/Resources/config/Gen12PlayerCompatibility.json').read_text())=={'enabled':True}
print('PASS: 8 baseline files unchanged; fixture difference exactly 27 directed entries across 7 templates; config present. This is a static fixture check, not a C# execution.')
