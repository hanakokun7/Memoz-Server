using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Memoz
{
    static public class global
    {
        static public AppDbContext db = new AppDbContext();
        static public String path = "/";
        public class tmp_file
        {
            public int type;
            public int identify;
            public Byte[] data;
        }
        static public Logic exec = new Logic();
    }
    public class Logic
    {
        public Memo load_memo(int id, int uid)
        {
            var tmp = global.db.Memos.FirstOrDefault(x => x.Id == id && x.UserId == uid);
            return tmp;
        }
        public Memo[] search(String keyword, int uid)
        {
            Memo[] tmp = global.db.Memos.Where(x=>EF.Functions.Like(x.Title, $"%{keyword}%") && x.UserId == uid).ToArray();
            return tmp;
        }
        public int new_memo(Memo tmp, global.tmp_file[] ta)
        {
            int mid = global.db.Memos.Count() > 0 ? global.db.Attaches.Select(x => x.Id).Max() + 1 : 0;
            tmp.Id = mid;

            if (ta.Count() >0)
            {
                int l = ta.Count();
                Attached_file e = new Attached_file();
                for (int i = 0; i < l; i++)
                {
                    Attach t = e.save(tmp.Id, ta[i].identify, ta[i].type, ta[i].data);
                    tmp.Attaches.Add(t);
                }

            }
            return 1;
        }
    }
    public class Attached_file{
        public Byte[] load(int id)
        {
            var a = global.db.Attaches.Find(id);
            String p = global.path + a.Path;
            byte[] tmp;
            if (File.Exists(p))
            {
                tmp = File.ReadAllBytes(p);
            } else
            {
                return null;
            }
            return tmp;
        }
        public Attach save(int id, int identify, int type, Byte[] t)
        {
            String p = global.path + (new Random()).Next(10000000, 100000000).ToString();
            Attach atc = new Attach(global.db.Attaches.Count() > 0 ? global.db.Attaches.Select(x => x.Id).Max() + 1 : 0, id, identify, type, p);
            global.db.Attaches.Add(atc);
            global.db.SaveChanges();
            File.WriteAllBytes(p, t);
            return atc;
        }
        public bool delete(int id)
        {
            var f = global.db.Attaches.Find(id);
            if (f != null)
            {
                global.db.Attaches.Remove(f);
                global.db.SaveChanges();
                return true;
            }
            return false;
        }
    }
}

