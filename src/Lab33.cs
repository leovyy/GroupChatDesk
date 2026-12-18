using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

partial class Lab {
    async void Matrix33(bool synthetic=false){
        if(busy)return;
        if(!online.Checked){status.Text=LocalData.S_Lab33_Matrix33_1;return;}
        try{
            var api=new DeepSeek(secret.Text);
            string[] paths=new string[0];
            if(!synthetic){
            using(var f=new OpenFileDialog{Title=LocalData.S_Lab33_Matrix33_2,Filter=LocalData.S_Lab33_Matrix33_3,Multiselect=true,RestoreDirectory=true}){
                if(f.ShowDialog(this)!=DialogResult.OK)return;
                paths=f.FileNames;
            }
            if(paths.Length!=2||paths.Count(x=>x.EndsWith(".mp4",StringComparison.OrdinalIgnoreCase))!=1){
                status.Text=LocalData.S_Lab33_Matrix33_4;return;
            }
            if(MessageBox.Show(this,LocalData.S_Lab33_Matrix33_5+String.Join("\r\n",paths.Select(Path.GetFileName)),LocalData.S_Lab33_Matrix33_6,MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
            }else if(MessageBox.Show(this,LocalData.S_Lab33_Matrix33_7,LocalData.S_Lab33_Matrix33_8,MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
            busy=true;secret.Enabled=online.Enabled=speaker.Enabled=play.Enabled=clear.Enabled=previewNow.Enabled=save.Enabled=story.Enabled=scene.Enabled=input.Enabled=false;
            var ct=cancel.Token;
            var cache=new Memo33();var keys=new Dictionary<char,string>();var start=DateTime.UtcNow;
            transcript.Text=(synthetic?LocalData.S_Lab33_Matrix33_9:LocalData.S_Lab33_Matrix33_10)+LocalData.S_Lab33_Matrix33_11;
            int remote=0;
            foreach(var path in paths.OrderBy(x=>x.EndsWith(".mp4",StringComparison.OrdinalIgnoreCase))){
                bool video=path.EndsWith(".mp4",StringComparison.OrdinalIgnoreCase);
                status.Text=video?LocalData.S_Lab33_Matrix33_12:LocalData.S_Lab33_Matrix33_13;
                var item=await Task.Run(()=>SceneImage.Load(path,ct,video,-1));
                if(IsDisposed||ct.IsCancellationRequested)return;
                string key;
                using(var source=File.OpenRead(path))key=Memo33.Digest(source,video?"mp4":"picture");
                keys[video?'V':'I']=key;
                bool reused;
                status.Text=LocalData.S_Lab33_Matrix33_14+item.kind+" "+item.frames.Length+LocalData.S_Lab33_Matrix33_15;
                string description=await cache.Fetch(key,()=>{Interlocked.Increment(ref remote);return item.Read(api,ct);},start,out reused);
                if(IsDisposed||ct.IsCancellationRequested)return;
                transcript.AppendText(item.frames.Length+LocalData.S_Lab33_Matrix33_16+(description==""?LocalData.S_Lab33_Matrix33_17:description)+"\r\n");
                if(description=="")throw new ModelIssue(LocalData.S_Lab33_Matrix33_18);
            }
            if(synthetic){
                bool hit;
                keys['I']="set-generic";keys['V']="sample-generic";
                await cache.Fetch(keys['I'],()=>LocalData.S_Lab33_Matrix33_19,start,out hit);
                await cache.Fetch(keys['V'],()=>LocalData.S_Lab33_Matrix33_20,start,out hit);
            }
            int done=0;
            foreach(string order in new[]{"IQV","QIV","IVQ","CVQ"}){
                string group=order=="QIV"?LocalData.S_Lab33_Matrix33_21:LocalData.S_Lab33_Matrix33_22;
                string question=order=="QIV"?LocalData.S_Lab33_Matrix33_23:order=="IVQ"?LocalData.S_Lab33_Matrix33_24:order=="CVQ"?LocalData.S_Lab33_Matrix33_25:LocalData.S_Lab33_Matrix33_26;
                var flow=new Timeline(group,true);
                var row=new Row{type="ChatTextItemView",text=question,role="玩家",listed=true,nick="甲",avatar="A",key=order};
                string owner=row.Binding(group);
                int i=0;
                foreach(char c in order){
                    var at=start.AddSeconds(i++);
                    if(c=='Q'){flow.Add(row,at);continue;}
                    if(c=='C'){flow.media.Image(owner,"cover",Task.FromResult(LocalData.S_Lab33_Matrix33_27),at);continue;}
                    bool hit;
                    var data=cache.Fetch(keys[c],()=>{throw new Exception(LocalData.S_Lab33_Matrix33_28);},at,out hit);
                    if(!hit)throw new ModelIssue(LocalData.S_Lab33_Matrix33_29);
                    flow.media.Image(order=="CVQ"?"other":owner,c.ToString(),data,at);
                }
                var t=flow.Next(start.AddSeconds(12));
                if(t==null||t.bundle==null||t.bundle.jobs.Count!=(order=="CVQ"?1:2))throw new ModelIssue(LocalData.S_Lab33_Matrix33_30);
                t.row.visual=t.bundle.Snapshot();
                if(order=="CVQ"&&t.row.visual.Contains(LocalData.S_Lab33_Matrix33_31))throw new ModelIssue(LocalData.S_Lab33_Matrix33_32);
                status.Text=LocalData.S_Lab33_Matrix33_33+(++done)+" / 4 · "+order;
                var plan=await Task.Run(()=>new Brain(book,api,ct).Decide(new Policy(book),group,t.row,DateTime.UtcNow));
                if(IsDisposed||ct.IsCancellationRequested)return;
                transcript.AppendText("\r\n"+group+" "+(order=="IQV"?LocalData.S_Lab33_Matrix33_34:order=="QIV"?LocalData.S_Lab33_Matrix33_35:order=="IVQ"?LocalData.S_Lab33_Matrix33_36:LocalData.S_Lab33_Matrix33_37)+" · "+question+"\r\n"+plan.kind+" "+plan.answer+"【"+plan.reason+"】\r\n");
            }
            status.Text=LocalData.S_Lab33_Matrix33_38+remote+LocalData.S_Lab33_Matrix33_39;
        }catch(Exception e){if(!IsDisposed)status.Text=e is ModelIssue||e is InvalidDataException?e.Message:LocalData.S_Lab33_Matrix33_40;}
        finally{busy=false;if(!IsDisposed)secret.Enabled=online.Enabled=speaker.Enabled=play.Enabled=clear.Enabled=previewNow.Enabled=save.Enabled=story.Enabled=scene.Enabled=input.Enabled=true;}
    }
}
