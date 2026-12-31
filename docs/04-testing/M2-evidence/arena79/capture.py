from pathlib import Path
from time import monotonic,sleep
import subprocess,threading,shlex,re,sys,math
root=Path(__file__).resolve().parent
package='com.duanma.arena79'
adb=sys.argv[1]
def shell(cmd):
    return subprocess.check_output([adb,'shell',cmd],timeout=10).decode(errors='replace').replace('\r','')
def active():
    return package in shell('dumpsys window | grep mCurrentFocus')
def temp():
    return shell('dumpsys battery | grep temperature').strip()
def measure(n):
    if not active():raise RuntimeError('Arena not in foreground')
    layers=[s for s in shell('dumpsys SurfaceFlinger --list').splitlines() if package in s and 'SurfaceView' in s and 'BLAST' in s and 'Background' not in s]
    assert len(layers)==1,layers
    surface=shlex.quote(layers[0])
    start=monotonic()
    motion=[]
    stop=threading.Event()
    def swipe():
        # Start with a push toward the opponent, then alternate horizontal directions.
        i=0
        while not stop.is_set():
            if not active():
                stop.set()
                break
            dx=200 if i%2==0 else -200
            duration=1450 if n==1 and i==0 else 720
            motion.append((round(monotonic()-start,2),dx,duration))
            shell(f'input swipe 372 802 {372+dx} 802 {duration}')
            i+=1
            stop.wait(.49)
    th=threading.Thread(target=swipe,daemon=True)
    out=root/f'run{n}.txt'
    if out.exists(): raise RuntimeError('Sample already exists')
    with out.open('w',encoding='utf8') as f:
        print(temp(),file=f)
        th.start()
        frames=set()
        first=None
        try:
            for j in range(90):
                if stop.is_set():raise RuntimeError('Focus lost')
                elapsed=monotonic()-start
                block=shell('dumpsys SurfaceFlinger --latency '+surface)
                pts={int(x) for x in re.findall(r'^(\d+)\s+(\d+)\s+(\d+)$',block,re.M) for x in [x[1]] if 0<int(x)<2**63-1}
                if not pts:raise RuntimeError('Missing timestamps')
                if first is None:first=max(pts)
                if frames and not frames.intersection(pts):raise RuntimeError('Buffer gap')
                frames.update(pts)
                print(f'# {elapsed:.3f}',file=f)
                print(block,file=f,flush=True)
                if j%10==0:print('focus',active(),file=f)
                if max(pts)-first>=60_000_000_000:break
                sleep(max(0,start+.92*(j+1)-monotonic()))
        finally:
            stop.set()
            th.join(5)
            print(temp(),file=f)
            print('swipes',motion,file=f)
        t=sorted(v for v in frames if first<=v<=first+60_000_000_000)
        print(n,len(t)-1,(t[-1]-first)/1e9,round(1e9*(len(t)-1)/(t[-1]-first),2),'FPS',len(motion),'swipes',flush=True)
        assert t[-1]-first>59_000_000_000
for i in range(1,4):measure(i)
