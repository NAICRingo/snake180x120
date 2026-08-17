using System.Runtime.InteropServices;
using System.Drawing;
using System.Windows.Forms;

namespace SnakeGame;

[ComVisible(true)]
public class SnakeBridge
{
    private readonly Form1 _form;
    private readonly string _scoresPath;

    public SnakeBridge(Form1 form)
    {
        _form = form;
        _scoresPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "snake.scores");
    }

    public void CloseWindow() => _form.Invoke(() => _form.Close());

    public string LoadScores()
    {
        try { return File.ReadAllText(_scoresPath); }
        catch { return "[]"; }
    }

    public void SaveScores(string json)
    {
        try { File.WriteAllText(_scoresPath, json); }
        catch { /* ok */ }
    }

    public void MoveWindow(int dx, int dy) => _form.Invoke(() =>
        _form.Location = new Point(_form.Location.X + dx, _form.Location.Y + dy));
}

public partial class Form1 : Form
{
    private string? _htmlPath;

    public Form1()
    {
        InitializeComponent();
        try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

        // Write HTML to temp file so X-UA-Compatible meta is honored (IE11 edge mode)
        _htmlPath = Path.Combine(Path.GetTempPath(), "snake.html");
        File.WriteAllText(_htmlPath, Html);
        FormClosed += (s, e) => { try { File.Delete(_htmlPath!); } catch { } };

        webBrowser.ObjectForScripting = new SnakeBridge(this);
        webBrowser.Navigate(_htmlPath);
    }

    const string Html = @"<!-- saved from url=(0014)about:internet --><!doctype html><html><head><meta charset=""utf-8""><meta http-equiv=""X-UA-Compatible"" content=""IE=edge""><title>Snake</title>
<style>html,body{margin:0;width:100%;height:100%;overflow:hidden;background:#222}body{padding:4px;box-sizing:border-box}canvas{display:block}</style>
</head><body><canvas id=""c"" width=""180"" height=""120""></canvas><script>
var c=document.getElementById('c'),x=c.getContext('2d'),S=6,W=30,H=20,snake,dir,next,food,bonus=[],rfruit=[],over,paused,won=false,hp=false,pendScore=false,deathScore=0,rewind,rewinds=0,history=[],scores=[],spd=150,wspd=150,tickId,bri=0,want=0,held={},showHelp=false,auto=false,autoBatch=30,part=[];
function reset(){snake=[{x:15,y:10},{x:14,y:10},{x:13,y:10}];dir=next={x:1,y:0};over=false;paused=false;won=false;showHelp=false;hp=false;pendScore=false;deathScore=0;rewind=false;history=[];bonus=[];rfruit=[];part=[];rewinds=0;food=makeFood();draw()}
function makeFood(){var p,t=0;do{p={x:Math.random()*W|0,y:Math.random()*H|0};t++}while(snake.some(function(s){return s.x==p.x&&s.y==p.y})&&t<10000);return t>=10000?null:p}
function burst(cx,cy,col){for(var i=0;i<10;i++)part.push({x:cx,y:cy,vx:(Math.random()-.5)*3,vy:(Math.random()-.5)*3,life:16,col:col})}
function tick(){if(rewind){if(!paused){if(history.length){var s=history.pop();if(pendScore){var i=scores.indexOf(deathScore);if(i>-1)scores.splice(i,1);pendScore=false;saveScores()}snake=s.s;food=s.f;dir=s.d;next=s.n;over=s.o;draw()}else{rewind=false}}return}
if(over||paused)return;history.push({s:snake.map(function(p){return{x:p.x,y:p.y}}),f:{x:food.x,y:food.y},d:{x:dir.x,y:dir.y},n:{x:next.x,y:next.y},o:over});if(history.length>40)history.shift();dir=next;var h={x:(snake[0].x+dir.x+W)%W,y:(snake[0].y+dir.y+H)%H};
if(snake.some(function(s){return s.x==h.x&&s.y==h.y})){over=true;pendScore=true;deathScore=snake.length;scores.push(deathScore);scores.sort(function(a,b){return b-a});scores.splice(5);saveScores();draw();return}
snake.unshift(h);var af=h.x==food.x&&h.y==food.y,ab=false,ar=false;for(var i=bonus.length;i--;)if(bonus[i].x==h.x&&bonus[i].y==h.y){bonus.splice(i,1);ab=true}for(var i=rfruit.length;i--;)if(rfruit[i].x==h.x&&rfruit[i].y==h.y){rfruit.splice(i,1);ar=true}if(ab)snake.unshift({x:h.x,y:h.y});if(ar)rewinds++;if(af||ab||ar)burst(h.x*S+3,h.y*S+3,af?'#CEFF00':ab?'#e55':'#5DCDF9');if(!af&&!ab)snake.pop();if(snake.length>=W*H){won=true;over=true;pendScore=true;deathScore=snake.length;scores.push(deathScore);scores.sort(function(a,b){return b-a});scores.splice(5);saveScores();draw();return}if(af){food=makeFood();var nf=makeFood();if(nf&&Math.random()<.2)bonus.push(nf);nf=makeFood();if(nf&&Math.random()<.2)rfruit.push(nf)}draw()}
function draw(){var v=bri|0,bg='rgb('+v+','+v+','+v+')';document.body.style.background=bg;x.fillStyle=bg;x.fillRect(0,0,180,120);x.fillStyle='#CEFF00';x.fillRect(food.x*S,food.y*S,S,S);bonus.forEach(function(b){var p=4+Math.sin(Date.now()/200)*2;x.fillStyle='#e55';x.fillRect(b.x*S+(6-p)/2,b.y*S+(6-p)/2,p,p)});rfruit.forEach(function(b){var p=4+Math.sin(Date.now()/200)*2;x.fillStyle='#5DCDF9';x.fillRect(b.x*S+(6-p)/2,b.y*S+(6-p)/2,p,p)});var t=(270-spd)/240,r=t>.5?64+(t-.5)*382|0:57+t*14|0,g=t>.5?255-(t-.5)*510|0:246+t*18|0,b=t>.5?104-(t-.5)*12|0:255-t*302|0,c='rgb('+r+','+g+','+b+')';x.fillStyle=c;snake.forEach(function(s,i){if(i)x.fillRect(s.x*S,s.y*S,S,S)});x.fillStyle=v>150?'#111':'#fff';x.fillRect(snake[0].x*S,snake[0].y*S,S,S);for(var i=part.length;i--;){var p=part[i];p.x+=p.vx;p.y+=p.vy;p.life--;if(p.life<=0)part.splice(i,1);else{x.globalAlpha=p.life/16;x.fillStyle=p.col;x.fillRect(p.x-1,p.y-1,2,2)}}x.globalAlpha=1;if(over||paused){x.fillStyle=v>150?'#111':'#fff';x.font='14px monospace';x.textAlign='center';x.fillText(over?(won?'YOU WIN!  [R]':'GAME OVER  [R]'):'PAUSED  [SPACE]',90,60);x.fillText('score: '+snake.length,90,78)}
if(showHelp){x.fillStyle='rgba(0,0,0,0.85)';x.fillRect(0,0,180,120);x.fillStyle='#fff';x.font='11px monospace';var lines=[['WASD','方向'],['R','重置'],['SPACE','暂停'],['T','倒带(需充能)'],['P','排行榜'],['Q/E','速度 +/-'],['N/M','亮度 +/-'],['G','AI 自动玩']];var lx=78,rx=84,ys=14,lh=15;lines.forEach(function(l,i){var y=ys+i*lh;x.textAlign='right';x.fillText(l[0],lx,y);x.textAlign='left';x.fillText(l[1],rx,y)});x.textAlign='center';x.font='9px monospace';x.fillStyle='#888';x.fillText('[ / 关闭 ]',90,116)}
if(held.p){x.fillStyle='rgba(0,0,0,0.7)';x.fillRect(0,0,180,120);x.fillStyle='#ff0';x.font='11px monospace';x.textAlign='center';x.fillText('HIGH SCORES',90,18);x.fillStyle='#fff';scores.forEach(function(s,i){x.fillText((i+1)+'...'+s,90,36+i*16)})}
if(auto){x.fillStyle='#5DCDF9';x.font='9px monospace';x.textAlign='center';x.fillText('AUTO',90,10)}if(rewind){x.fillStyle='rgba(93,205,249,0.25)';x.fillRect(0,0,180,120);x.fillStyle='#fff';x.font='11px monospace';x.textAlign='center';x.fillStyle='#5DCDF9';x.fillRect(68,106,6,6);x.fillStyle='#fff';x.fillText('x '+rewinds,90,112)}}
var dragging=false,dx=0,dy=0;
document.onmousedown=function(e){e=e||window.event;dragging=true;dx=e.screenX;dy=e.screenY;return false};
document.onmousemove=function(e){if(dragging){e=e||window.event;window.external.MoveWindow(e.screenX-dx,e.screenY-dy);dx=e.screenX;dy=e.screenY}return false};
document.onmouseup=function(){dragging=false};
document.onkeydown=function(e){e=e||window.event;if(e.keyCode==27){window.external.CloseWindow();return false}var k=String.fromCharCode(e.keyCode).toLowerCase(),d={w:{x:0,y:-1},s:{x:0,y:1},a:{x:-1,y:0},d:{x:1,y:0}}[k];if(e.keyCode==32&&!over&&!showHelp){paused=!paused;draw()}if(k=='r')reset();if(k=='t'){if(!rewind&&rewinds>0){rewind=true;rewinds--}else if(rewind)rewind=false;draw()}if(k=='p'){held.p=1;draw()}if(k=='g'){auto=!auto;draw();return false}if(e.keyCode==191&&!e.shiftKey){if(!over){if(!showHelp){hp=paused;paused=true}else paused=hp}showHelp=!showHelp;if(showHelp)held.p=0;draw();return false}if(k=='n'||k=='m'||k=='q'||k=='e')held[k]=1;if(d&&d.x!=-dir.x&&d.y!=-dir.y)next=d;return false};
document.onkeyup=function(e){var c=String.fromCharCode((e||window.event).keyCode).toLowerCase();held[c]=0;if(c=='p')draw();return false};
window.onblur=function(){held={};if(!over){paused=true;draw()}};
function autoMove(){var h=snake[0],o=h.x*H+(h.x%2?H-1-h.y:h.y),t=(o+1)%(W*H),X=(t/H)|0,r=t%H,Y=(X%2?H-1-r:r),dx=(X-h.x+W)%W,dy=(Y-h.y+H)%H,d;if(dx==1)d={x:1,y:0};else if(dx==W-1)d={x:-1,y:0};else if(dy==1)d={x:0,y:1};else d={x:0,y:-1};var nx=(h.x+d.x+W)%W,ny=(h.y+d.y+H)%H,hit=false;for(var i=0;i<snake.length;i++)if(snake[i].x==nx&&snake[i].y==ny){hit=true;break}if(hit){var cand=[[1,0],[-1,0],[0,1],[0,-1]],ok=null;for(var j=0;j<cand.length;j++){var c=cand[j],xx=(h.x+c[0]+W)%W,yy=(h.y+c[1]+H)%H,coll=false;for(var k=0;k<snake.length;k++)if(snake[k].x==xx&&snake[k].y==yy){coll=true;break}if(!coll){ok={x:c[0],y:c[1]};break}}if(ok)next=ok}else next=d}
function loop(){tickId=setTimeout(loop,spd|0);if(auto){var n=autoBatch;while(n--){autoMove();tick()}}else tick()}
setInterval(function(){if(held.n)want=Math.max(0,want-3);if(held.m)want=Math.min(255,want+3);if(held.q)wspd=Math.min(270,wspd+3);if(held.e)wspd=Math.max(30,wspd-3);if(Math.abs(bri-want)>.2){bri+=(want-bri)*.22;draw()}if(Math.abs(spd-wspd)>.2)spd+=(wspd-spd)*.22},16);
function loadScores(){try{scores=JSON.parse(window.external.LoadScores())}catch(e){}}
function saveScores(){try{window.external.SaveScores(JSON.stringify(scores))}catch(e){}}
loadScores();reset();loop();
</script></body></html>";
}
