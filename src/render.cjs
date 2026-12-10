const fs = require('fs');
const path = require('path');
const {chromium} = require('./runtime/node_modules/playwright-core');
async function main() {
 const [input, output] = process.argv.slice(2);
 const root = __dirname;
 const executablePath=['C:/Program Files/Google/Chrome/Application/chrome.exe','C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe','C:/Program Files/Microsoft/Edge/Application/msedge.exe'].find(p=>fs.existsSync(p));
 if(!executablePath)throw Error('需要本机安装 Chrome 或 Edge 才能完成本地布局。');
 const browser = await chromium.launch({executablePath,headless:true});
 try {
  const page = await browser.newPage();
  await page.route('**/*', route => route.abort());
  await page.setContent('<html><head><meta charset="utf-8"></head><body><div id="host"></div></body></html>');
  await page.addScriptTag({path:path.join(root,'assets/mermaid.min.js')});
  const result = await page.evaluate(async code => {
   if (!/^\s*(?:%%[^\n]*\n\s*)*(?:flowchart|graph)\s+(TD|TB|BT|LR|RL)\b/.test(code)) throw Error('此版本支持 flowchart / graph 流程图。请使用 flowchart TD 或 flowchart LR 开头。');
   mermaid.initialize({startOnLoad:false,securityLevel:'strict',theme:'default',fontFamily:'Microsoft YaHei, sans-serif',flowchart:{htmlLabels:false,curve:'linear',useMaxWidth:false},maxTextSize:100000});
   const diagram = await mermaid.mermaidAPI.getDiagramFromText(code);
   const data = diagram.db.getData();
   const {svg} = await mermaid.render('diagram',code);
   document.getElementById('host').innerHTML = svg;
   const el = document.querySelector('#host svg');
   function box(e) {const r=e.getBBox(), m=e.getCTM();const ps=[[r.x,r.y],[r.x+r.width,r.y],[r.x,r.y+r.height],[r.x+r.width,r.y+r.height]].map(([x,y])=>new DOMPoint(x,y).matrixTransform(m));return {x:Math.min(...ps.map(p=>p.x)),y:Math.min(...ps.map(p=>p.y)),w:Math.max(...ps.map(p=>p.x))-Math.min(...ps.map(p=>p.x)),h:Math.max(...ps.map(p=>p.y))-Math.min(...ps.map(p=>p.y))};}
   function label(s){const d=document.createElement('div');d.innerHTML=String(s||'').replace(/<br\s*\/?\s*>/gi,'\n');return d.textContent;}
   const nodes = data.nodes.filter(n=>!n.isGroup).map(n=>{const elem=document.getElementById(n.domId)||Array.from(el.querySelectorAll('g.node')).find(e=>e.id===n.id||e.getAttribute('data-id')===n.id||e.id.startsWith('flowchart-'+n.id+'-'));if(!elem) throw Error('无法定位节点 '+n.id); return {id:n.id,label:label(n.label),shape:n.shape,...box(elem)};});
   const groups=Array.from(el.querySelectorAll('g.cluster')).map(e=>({id:e.id,label:e.querySelector('.cluster-label')?.textContent||'',...box(e.querySelector('rect')||e)}));
   const known=new Set(nodes.map(n=>n.id));
   if(data.edges.some(e=>!known.has(e.start)||!known.has(e.end)))throw Error('当前版本不支持连接到子图边框。请把连线端点改为子图内的具体节点。');
   const edges = data.edges.map(e=>({from:e.start,to:e.end,label:label(e.label),type:e.type,stroke:e.stroke}));
   if(!nodes.length) throw Error('没有找到可生成的节点');
   return {nodes,edges,groups,direction:diagram.db.getDirection()};
  },fs.readFileSync(input,'utf8'));
  fs.writeFileSync(output,JSON.stringify(result),'utf8');
 } finally { await browser.close(); }
}
main().catch(e=>{console.error(e.message);process.exitCode=1;});
