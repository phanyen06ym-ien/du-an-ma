from pathlib import Path
import math, re, csv
root=Path(__file__).resolve().parent
def measure(f):
 s=f.read_text(encoding='utf8')
 blocks=re.split(r'^# [\d.]+\n',s,flags=re.M)[1:]
 def times(b):
  return {int(x) for x in re.findall(r'^\d+\s+(\d+)\s+\d+$',b,re.M) if 0<int(x)<2**63-1}
 sets=[times(b) for b in blocks]
 if not all(sets): raise ValueError('empty buffer')
 overlap=min(len(x & y) for x,y in zip(sets,sets[1:]))
 start=max(sets[0])
 ts=sorted(x for x in set.union(*sets) if start<=x<=start+60_000_000_000)
 dt=[(b-a)/1e6 for a,b in zip(ts,ts[1:])]
 sec=(ts[-1]-start)/1e9
 k=len(dt)
 temps=[int(x)/10 for x in re.findall('temperature: (\\d+)',s)]
 row=[f.stem,round(sec,4),k,round(k/sec,2),round(sum(dt)/k,2),round(sorted(dt)[math.ceil(.95*k)-1],2),round(max(dt),2),sum(x>50 for x in dt),overlap,s.count('focus False'),*temps]
 print(row)
 return row
rows=[measure(f) for f in sorted(root.glob('run*.txt'))]
if len(rows)==3 and all(len(row)==12 for row in rows):
 with (root/'summary.csv').open('w',newline='') as h:
  w=csv.writer(h)
  w.writerow('run seconds intervals fps mean_ms p95_ms max_ms over50ms min_overlap focus_misses battery_start_C battery_end_C'.split())
  w.writerows(rows)
