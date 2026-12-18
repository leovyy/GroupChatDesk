using System;
using System.Linq;
using System.Collections.Generic;
using System.IO;
using System.Text;


partial class MemoryBank {
    const string ArchiveRoom=LocalData.S_Archive_ArchiveRoom_1;
    public string History(MemoryBank extra=null){
        lock(gate){
            if(Warning!="")return "历史资料："+Warning;
            bool newer=extra!=null&&extra.Warning==""&&extra.db.notes.Any(x=>x.group==Hash(ArchiveRoom));
            var baseData=db.notes.Where(x=>x.group==Hash(ArchiveRoom)).ToList();
            var additions=newer?extra.db.notes.Where(x=>x.group==Hash(ArchiveRoom)).ToList():new List<Memo>();

            if(newer&&baseData.Any()&&baseData.Max(x=>x.latest)>=additions.Min(x=>x.start))return LocalData.S_Archive_History_1;
            var people=baseData.Concat(additions).GroupBy(Key).Select(g=>new Memo{person=g.First().person,
                field=g.First().field,value=g.First().value,start=g.Min(x=>x.start),latest=g.Max(x=>x.latest),
                count=g.Sum(x=>x.count)}).GroupBy(x=>x.person).ToList();
            if(people.Count==0)return LocalData.S_Archive_History_2;
            var lines=new List<string>{"",LocalData.S_Archive_History_3+(newer?(baseData.Count>0?LocalData.S_Archive_History_4:LocalData.S_Archive_History_5):LocalData.S_Archive_History_6)+LocalData.S_Archive_History_7,
                (extra!=null&&extra.Warning!=""?LocalData.S_Archive_History_8:"")+"参与合计 "+people.Sum(g=>g.Where(x=>x.field=="参与").Sum(x=>x.count))+LocalData.S_Archive_History_9,
                people.Count+" 个匿名账号，"+people.Count(g=>g.Any(x=>x.field=="疑问线索"))+" 个有提问主题，"+
                people.Count(g=>g.Any(x=>x.field=="自述线索"))+LocalData.S_Archive_History_10,
                LocalData.S_Archive_History_11,""};
            foreach(var g in people.OrderByDescending(x=>x.Any(y=>y.field=="自述线索")).ThenByDescending(x=>x.Count())){
                var events=g.First(x=>x.field=="参与");
                var role=g.Where(x=>x.field=="自述线索").OrderBy(x=>x.latest).Select(x=>x.value);
                var topics=g.Where(x=>x.field=="疑问线索").OrderByDescending(x=>x.count).Select(x=>x.value+" ×"+x.count);
                lines.Add("成员 "+g.Key.Substring(0,7)+"   "+Date(events.start)+" – "+Date(events.latest)+"   "+events.count+" 条");
                if(role.Any())lines.Add("    当时提过    "+String.Join("、",role));
                if(topics.Any())lines.Add("    疑问线索    "+String.Join("    ",topics));
            }
            return String.Join("\r\n",lines);
        }
    }
    static string Date(long ticks){return new DateTime(ticks,DateTimeKind.Utc).AddHours(8).ToString("MM/dd");}
}
