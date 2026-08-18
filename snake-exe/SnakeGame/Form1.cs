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

    const string Html = @"<!-- saved from url=(0014)about:internet --><!doctype html>
<html><head>
<meta http-equiv=""X-UA-Compatible"" content=""IE=9""><meta charset=""utf-8""><title>Snake</title>
<style>html,body{margin:0;width:100%;height:100%;overflow:hidden;background:#222}body{padding:4px;box-sizing:border-box}canvas{display:block}</style>
</head><body><canvas id=""c"" width=""180"" height=""120""></canvas><script>

var canvas=document.getElementById('c'),ctx=canvas.getContext('2d');
var SIZE=6,W=30,H=20,MAX_HISTORY=40;
var state={
  snake:[],dir:{x:1,y:0},next:{x:1,y:0},food:null,bonus:[],rewindFruit:[],history:[],
  particles:[],scores:[],over:false,paused:false,won:false,rewind:false,rewinds:0,
  pendingScore:false,deathScore:0,brightness:0,targetBrightness:0,speed:150,targetSpeed:150,
  help:false,helpPaused:false,auto:false,autoBatch:30,held:{}
};

function copySnake(){return state.snake.map(function(p){return{x:p.x,y:p.y}})}
function randomCell(){return{x:Math.random()*W|0,y:Math.random()*H|0}}
function makeFood(){var p,tries=0;do{p=randomCell();tries++}while(state.snake.some(function(s){return s.x==p.x&&s.y==p.y})&&tries<10000);return tries>=10000?null:p}
function burst(cx,cy,color){for(var i=0;i<10;i++)state.particles.push({x:cx,y:cy,vx:(Math.random()-.5)*3,vy:(Math.random()-.5)*3,life:16,color:color})}

function reset(){
  state.snake=[{x:15,y:10},{x:14,y:10},{x:13,y:10}];state.dir=state.next={x:1,y:0};
  state.over=state.paused=state.won=state.help=state.helpPaused=state.rewind=false;
  state.pendingScore=false;state.deathScore=0;state.history=[];state.bonus=[];state.rewindFruit=[];
  state.particles=[];state.rewinds=0;state.food=makeFood();draw()
}
function saveScore(score){state.pendingScore=true;state.deathScore=score;state.scores.push(score);state.scores.sort(function(a,b){return b-a});state.scores.splice(5);saveScores()}
function undoDeathScore(){if(!state.pendingScore)return;var i=state.scores.indexOf(state.deathScore);if(i>-1)state.scores.splice(i,1);state.pendingScore=false;saveScores()}
function recordHistory(){state.history.push({snake:copySnake(),food:state.food,dir:{x:state.dir.x,y:state.dir.y},next:{x:state.next.x,y:state.next.y},over:state.over});if(state.history.length>MAX_HISTORY)state.history.shift()}
function rewindStep(){if(state.history.length){var frame=state.history.pop();undoDeathScore();state.snake=frame.snake;state.food=frame.food;state.dir=frame.dir;state.next=frame.next;state.over=frame.over;draw()}else state.rewind=false}

function step(){
  if(state.rewind){if(!state.paused)rewindStep();return}
  if(state.over||state.paused)return;
  recordHistory();state.dir=state.next;
  var head={x:(state.snake[0].x+state.dir.x+W)%W,y:(state.snake[0].y+state.dir.y+H)%H};
  if(state.snake.some(function(s){return s.x==head.x&&s.y==head.y})){state.over=true;saveScore(state.snake.length);draw();return}

  state.snake.unshift(head);var ateFood=head.x==state.food.x&&head.y==state.food.y,ateBonus=false,ateRewind=false;
  for(var i=state.bonus.length;i--;)if(state.bonus[i].x==head.x&&state.bonus[i].y==head.y){state.bonus.splice(i,1);ateBonus=true}
  for(var i=state.rewindFruit.length;i--;)if(state.rewindFruit[i].x==head.x&&state.rewindFruit[i].y==head.y){state.rewindFruit.splice(i,1);ateRewind=true}
  if(ateBonus)state.snake.unshift({x:head.x,y:head.y});
  if(ateRewind)state.rewinds++;
  if(ateFood||ateBonus||ateRewind)burst(head.x*SIZE+3,head.y*SIZE+3,ateFood?'#CEFF00':ateBonus?'#e55':'#5DCDF9');
  if(!ateFood&&!ateBonus)state.snake.pop();
  if(state.snake.length>=W*H){state.won=state.over=true;saveScore(state.snake.length);draw();return}
  if(ateFood){state.food=makeFood();spawnRewards()}
  draw()
}
function spawnRewards(){var p=makeFood();if(p&&Math.random()<.2)state.bonus.push(p);p=makeFood();if(p&&Math.random()<.2)state.rewindFruit.push(p)}

function backgroundColor(){var v=state.brightness|0;return'rgb('+v+','+v+','+v+')'}
function snakeColor(){var t=(270-state.speed)/240,r=t>.5?64+(t-.5)*382|0:57+t*14|0,g=t>.5?255-(t-.5)*510|0:246+t*18|0,b=t>.5?104-(t-.5)*12|0:255-t*302|0;return'rgb('+r+','+g+','+b+')'}
function drawItems(){ctx.fillStyle='#CEFF00';ctx.fillRect(state.food.x*SIZE,state.food.y*SIZE,SIZE,SIZE);drawFruit(state.bonus,'#e55');drawFruit(state.rewindFruit,'#5DCDF9')}
function drawFruit(items,color){var p=4+Math.sin(Date.now()/200)*2;ctx.fillStyle=color;items.forEach(function(item){ctx.fillRect(item.x*SIZE+(6-p)/2,item.y*SIZE+(6-p)/2,p,p)})}
function drawSnake(){ctx.fillStyle=snakeColor();state.snake.forEach(function(s,i){if(i)ctx.fillRect(s.x*SIZE,s.y*SIZE,SIZE,SIZE)});ctx.fillStyle=state.brightness>150?'#111':'#fff';var h=state.snake[0];ctx.fillRect(h.x*SIZE,h.y*SIZE,SIZE,SIZE)}
function drawParticles(){for(var i=state.particles.length;i--;){var p=state.particles[i];p.x+=p.vx;p.y+=p.vy;p.life--;if(p.life<=0)state.particles.splice(i,1);else{ctx.globalAlpha=p.life/16;ctx.fillStyle=p.color;ctx.fillRect(p.x-1,p.y-1,2,2)}}ctx.globalAlpha=1}
function drawOverlay(){if(state.over||state.paused){ctx.fillStyle=state.brightness>150?'#111':'#fff';ctx.font='14px monospace';ctx.textAlign='center';ctx.fillText(state.over?(state.won?'YOU WIN!  [R]':'GAME OVER  [R]'):'PAUSED  [SPACE]',90,60);ctx.fillText('score: '+state.snake.length,90,78)}}
function drawHelp(){if(!state.help)return;ctx.fillStyle='rgba(0,0,0,0.85)';ctx.fillRect(0,0,180,120);ctx.fillStyle='#fff';ctx.font='11px monospace';var lines=[['WASD','方向'],['R','重置'],['SPACE','暂停'],['T','倒带(需充能)'],['P','排行榜'],['Q/E','速度 +/-'],['N/M','亮度 +/-'],['G','AI 自动玩']];lines.forEach(function(line,i){var y=14+i*15;ctx.textAlign='right';ctx.fillText(line[0],78,y);ctx.textAlign='left';ctx.fillText(line[1],84,y)});ctx.textAlign='center';ctx.font='9px monospace';ctx.fillStyle='#888';ctx.fillText('[ / 关闭 ]',90,116)}
function drawScores(){if(!state.held.p)return;ctx.fillStyle='rgba(0,0,0,0.7)';ctx.fillRect(0,0,180,120);ctx.fillStyle='#ff0';ctx.font='11px monospace';ctx.textAlign='center';ctx.fillText('HIGH SCORES',90,18);ctx.fillStyle='#fff';state.scores.forEach(function(score,i){ctx.fillText((i+1)+'...'+score,90,36+i*16)})}
function drawStatus(){if(state.auto){ctx.fillStyle='#5DCDF9';ctx.font='9px monospace';ctx.textAlign='center';ctx.fillText('AUTO',90,10)}if(state.rewind){ctx.fillStyle='rgba(93,205,249,0.25)';ctx.fillRect(0,0,180,120);ctx.fillStyle='#5DCDF9';ctx.fillRect(68,106,6,6);ctx.fillStyle='#fff';ctx.font='11px monospace';ctx.textAlign='center';ctx.fillText('x '+state.rewinds,90,112)}}
function draw(){var bg=backgroundColor();document.body.style.background=bg;ctx.fillStyle=bg;ctx.fillRect(0,0,180,120);drawItems();drawSnake();drawParticles();drawOverlay();drawHelp();drawScores();drawStatus()}

var dragging=false,dragX=0,dragY=0;
document.onmousedown=function(e){e=e||window.event;dragging=true;dragX=e.screenX;dragY=e.screenY;return false};
document.onmousemove=function(e){if(dragging){e=e||window.event;window.external.MoveWindow(e.screenX-dragX,e.screenY-dragY);dragX=e.screenX;dragY=e.screenY}return false};
document.onmouseup=function(){dragging=false};

function keyName(e){return String.fromCharCode(e.keyCode).toLowerCase()}
function toggleHelp(){if(state.over)return;if(!state.help){state.helpPaused=state.paused;state.paused=true}else state.paused=state.helpPaused;state.help=!state.help;if(state.help)state.held.p=0;draw()}
document.onkeydown=function(e){
  e=e||window.event;if(e.keyCode==27){window.external.CloseWindow();return false}
  var k=keyName(e),d={w:{x:0,y:-1},s:{x:0,y:1},a:{x:-1,y:0},d:{x:1,y:0}}[k];
  if(e.keyCode==32&&!state.over&&!state.help){state.paused=!state.paused;draw()}
  if(k=='r')reset();
  if(k=='t'){if(!state.rewind&&state.rewinds>0){state.rewind=true;state.rewinds--}else if(state.rewind)state.rewind=false;draw()}
  if(k=='p'){state.held.p=1;draw()}
  if(k=='g'){state.auto=!state.auto;draw();return false}
  if(e.keyCode==191&&!e.shiftKey){toggleHelp();return false}
  if(k=='n'||k=='m'||k=='q'||k=='e')state.held[k]=1;
  if(d&&d.x!=-state.dir.x&&d.y!=-state.dir.y)state.next=d;
  return false
};
document.onkeyup=function(e){var k=keyName(e||window.event);state.held[k]=0;if(k=='p')draw();return false};
window.onblur=function(){state.held={};if(!state.over){state.paused=true;draw()}};

function isOccupied(x,y){for(var i=0;i<state.snake.length;i++)if(state.snake[i].x==x&&state.snake[i].y==y)return true;return false}
function reachable(x,y,occupied){var seen=[],queue=[[x,y]],count=0;while(queue.length){var p=queue.pop(),px=p[0],py=p[1],id=px*H+py;if(seen[id])continue;seen[id]=1;count++;if(px>0&&!seen[(px-1)*H+py]&&!occupied[(px-1)*H+py])queue.push([px-1,py]);if(px<W-1&&!seen[(px+1)*H+py]&&!occupied[(px+1)*H+py])queue.push([px+1,py]);if(py>0&&!seen[px*H+py-1]&&!occupied[px*H+py-1])queue.push([px,py-1]);if(py<H-1&&!seen[px*H+py+1]&&!occupied[px*H+py+1])queue.push([px,py+1])}return count}
function autoMove(){
  var head=state.snake[0],dirs=[{x:1,y:0},{x:-1,y:0},{x:0,y:1},{x:0,y:-1}],best=null,bestScore=-1e9;if(!state.food)state.food=makeFood();
  var foodDistance=Math.abs(state.food.x-head.x)+Math.abs(state.food.y-head.y),occupied=[];for(var j=0;j<state.snake.length-1;j++)occupied[state.snake[j].x*H+state.snake[j].y]=1;var spaceWeight=state.snake.length>8?state.snake.length*.05:0;
  for(var i=0;i<dirs.length;i++){var d=dirs[i],nx=head.x+d.x,ny=head.y+d.y;if(nx<0||nx>=W||ny<0||ny>=H||isOccupied(nx,ny))continue;var distance=Math.abs(state.food.x-nx)+Math.abs(state.food.y-ny),score=-distance*2+(d.x==state.dir.x&&d.y==state.dir.y?0.8:0)+(foodDistance<10?Math.random()*.5:Math.random()*2)+reachable(nx,ny,occupied)*spaceWeight;if(score>bestScore){bestScore=score;best=d}}
  if(best)state.next=best
}
function loop(){setTimeout(loop,state.speed|0);if(state.auto){var steps=state.autoBatch;while(steps--){autoMove();step()}}else step()}
function smoothSettings(){if(state.held.n)state.targetBrightness=Math.max(0,state.targetBrightness-3);if(state.held.m)state.targetBrightness=Math.min(255,state.targetBrightness+3);if(state.held.q)state.targetSpeed=Math.min(270,state.targetSpeed+3);if(state.held.e)state.targetSpeed=Math.max(30,state.targetSpeed-3);if(Math.abs(state.brightness-state.targetBrightness)>.2){state.brightness+=(state.targetBrightness-state.brightness)*.22;draw()}if(Math.abs(state.speed-state.targetSpeed)>.2)state.speed+=(state.targetSpeed-state.speed)*.22}

function loadScores(){try{state.scores=JSON.parse(window.external.LoadScores())}catch(e){state.scores=[]}}
function saveScores(){try{window.external.SaveScores(JSON.stringify(state.scores))}catch(e){}}

loadScores();reset();setInterval(smoothSettings,16);loop();
</script></body></html>
";
}
