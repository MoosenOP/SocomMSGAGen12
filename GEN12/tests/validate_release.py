from pathlib import Path
import json
root=Path(__file__).resolve().parents[1]
d=json.loads((root/'source/Resources/db/CustomItems/gen12_socom_clones.json').read_text(encoding='utf-8'))
o=json.loads((root/'source/Resources/db/TraderSOCOM/additional_offers.json').read_text(encoding='utf-8'))
e=json.loads((root/'tests/revision_expectations.json').read_text(encoding='utf-8'))
assert set(d)==set(e['originalIds'])|{e['newId']}|set(e['revisionBNewIds'].values())
assert len(d)==28
assert set(o['loyal_level_items'])==set(e['existingOfferIds'])|{e['newId']}|set(e['revisionBNewIds'].values())
assert set(o['barter_scheme'])==set(o['loyal_level_items'])=={x['_tpl'] for x in o['items']}
assert len(o['items'])==26 and all(x==3 for x in o['loyal_level_items'].values())
for k,v in e['donorBarrelPrefab'].items(): assert d[k]['overrideProperties']['Prefab']==v
for k,v in e['priorConflicts'].items(): assert d[k]['overrideProperties'].get('ConflictingItems')==v
for v in d.values():
 for l in v['locales'].values():
  assert 'SOCOM' not in l['shortName']
  if v['overrideProperties'].get('BackgroundColor')=='violet': assert l['name'].endswith(' SOCOM')
assert d['69a3fcb7d52cb670bd1a9d80']['overrideProperties']['Cartridges'][0]['_max_count']==12
assert d['ecb2420b6aef87a42c2407b6']['overrideProperties']['Cartridges'][0]['_max_count']==17
for a,b in zip(e['customHandguardIds'][:2],e['customHandguardIds'][2:]):
 x,y=d[a]['overrideProperties'],d[b]['overrideProperties'];assert y['Ergonomics']==x['Ergonomics']+1;assert '6.5' in d[a]['locales']['en']['name'] and '6.5' in d[b]['locales']['en']['name']
 assert y['Prefab']['path']=='gen12_sbs7.bundle'
manifest=json.loads((root/'assets/bundles.json').read_text(encoding='utf-8'))
assert {v['key'] for v in manifest['manifest']}=={p.name for p in (root/'assets/bundles').glob('*.bundle')}=={'gen12_sbs7.bundle','gen12_sbs7_black.bundle'}
assert 'gen12_pdw_barrel_725.bundle' not in json.dumps(d)
cs=(root/'source/Gen12StandardCompatibility.cs').read_text(encoding='utf-8');assert cs.count('        Extend("')==e['expectedCalls']
assert 'Extend("5db7c8f937454c211a9b6abf", "mod_magazine"' in cs
assert 'Extend("576165642459773c7a400233"' not in cs
assert '~1.21.0' in (root/'source/Mod.cs').read_text(encoding='utf-8')
assert '~1.20.0' not in (root/'source/Mod.cs').read_text(encoding='utf-8')
for k,stats in e['revisionBStats'].items():
 assert all(d[k]['overrideProperties'][a]==v for a,v in stats.items())
for i,(donor,k) in enumerate(e['revisionBNewIds'].items()):
 v=d[k]; p=v['overrideProperties'];assert p['BackgroundColor']=='violet' and v['addtoTraders']==False and not v['traders']
 assert all(s['_parent']==k for s in p['Slots'])
 assert len({s['_id'] for s in p['Slots']})==len(p['Slots'])
 if i<3:
  for side in ('mod_mount_001','mod_mount_002'):
   slot=next(s for s in p['Slots'] if s['_name']==side)
   assert not set(e['directGripIds']) & set(slot['_props']['filters'][0]['Filter'])
  assert not any(f'Extend("{donor}", "mod_mount_002"' in l and any(g in l for g in e['directGripIds']) for l in cs.splitlines())
 else:
  slot=next(s for s in p['Slots'] if s['_name']=='mod_foregrip')
  assert set(e['directGripIds'])<=set(slot['_props']['filters'][0]['Filter'])
 for receiver in e['receiverIds']:
  call=next(l for l in cs.splitlines() if f'Extend("{receiver}", "mod_handguard"' in l)
  assert k in call
  if receiver in d:
   slot=next(s for s in d[receiver]['overrideProperties']['Slots'] if s['_name']=='mod_handguard')
   assert k in slot['_props']['filters'][0]['Filter']
# Verify exactly the intended JSON field changes against Revision B.
import hashlib,copy
four=list(e['revisionBNewIds'].values())[:3]
for k,v in d.items():
 restored=copy.deepcopy(v)
 if k in four:
  s=next(s for s in restored['overrideProperties']['Slots'] if s['_name']=='mod_mount_002')
  s['_props']['filters'][0]['Filter'].extend(e['directGripIds'])
 assert hashlib.sha256(json.dumps(restored,sort_keys=True,ensure_ascii=False).encode()).hexdigest()==e['revisionBBaselineItemHashes'][k],k
live=(root/'source/Gen12ChevronFilterCompatibility.cs').read_text(encoding='utf-8')
assert 'OnLoadOrder.PostLoad + 50_004' in live
assert len(e['revisionCTargets'])==16
for k,slot in e['revisionCTargets'].items(): assert f'("{k}", "{slot}")' in live
for k in e['revisionCReferences']: assert k in live
assert all(g not in live for g in e['directGripIds'])
assert 'filter.Filter.Add(id)' in live and 'filter.Filter.Clear' not in live
assert 'mod_mount_002' not in live
assert 'RevisionD1_SPT416.zip' in (root/'BUILD_RELEASE.ps1').read_text()
print('PASS: 28 IDs, 26 offers, two bundles; only three erroneous side filters changed in item JSON. 16 target slots use live Chevron reference; no new slot IDs or hardcoded foregrip list in the new runtime routine. Compilation and runtime pending.')
