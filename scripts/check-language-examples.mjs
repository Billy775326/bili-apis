import {spawnSync} from 'node:child_process';
const [language,separator,...command]=process.argv.slice(2);
if(!['python','go','java','csharp'].includes(language)||separator!=='--'||!command.length)throw Error('Usage: node scripts/check-language-examples.mjs LANGUAGE -- COMMAND ARGS...');
const fixtures=[
 ['nonempty',{code:0,data:{list:[{},{}]}},2],['empty',{code:0,data:{list:[]}},0],
 ['business-error',{code:-352,data:{list:[]}},null],['missing-code',{data:{list:[]}},null],['boolean-code',{code:false,data:{list:[]}},null],['string-code',{code:'0',data:{list:[]}},null],['missing-list',{code:0,data:{}},null],['wrong-list',{code:0,data:{list:{}}},null],['invalid-json','<html>synthetic</html>',null],['oversized',' '.repeat(4*1024*1024+1),null]
];
for(const [name,data,count] of fixtures){const input=typeof data==='string'?data:JSON.stringify(data);const r=spawnSync(command[0],[...command.slice(1),'--check-json'],{input,encoding:'utf8',timeout:30000,maxBuffer:8388608});if(r.error)throw Error(language+': cannot run '+name+' ('+r.error.code+')');if(count===null){if(r.status===0||r.stdout.trim()||!r.stderr.trim())throw Error(language+': invalid response accepted: '+name);}else{if(r.status!==0)throw Error(language+': valid response rejected: '+name);const output=JSON.parse(r.stdout);if(output.count!==count||Object.keys(output).length!==1)throw Error(language+': unexpected summary: '+name);}}
console.log(JSON.stringify({language,fixtures:fixtures.length,passed:fixtures.length,network_requests:0}));
