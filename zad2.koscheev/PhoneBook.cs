using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad2.koscheev
{
    class PhoneBook
    {
        List<Contact> con;
        public PhoneBook()
        {
            con = new List<Contact>();
        }
        //получить все контакты
        public List<Contact> GAL()
        {
            return con;
        }
        //поиск по имени(частичное совпадение)
        public List<Contact> FBN(string name)
        {
            List<Contact> res = new List<Contact>();
            foreach (Contact c in con)
            {
                if (c.Name.ToLower().Contains(name.ToLower()))
                {
                    res.Add(c);
                }
            }
            return res;
        }
        //добавить контакт по объекту
        public bool AC(Contact cont)
        {
            if (cont == null) return false;
            foreach (Contact c in con)
            {
                if (c.Name == cont.Name && c.Phone == cont.Phone) return false;
            }
            con.Add(cont);
            return true;
        }
        //добавить контакт по имени и телефону
        public bool AC(string name, string phone)
        {
            if (name == "" || name == null) return false;
            if (phone == "" || phone == null) return false;
            Contact newcon = new Contact();
            newcon.Name = name.Trim();
            newcon.Phone = phone.Trim();
            return AC(newcon);
        }
        //удалить контакт по объекту
        public bool RC(Contact conts)
        {
            if (conts == null) return false;
            for (int i = 0; i < con.Count; i++)
            {
                if (con[i] == conts)
                {
                    con.RemoveAt(i);
                    return true;
                }
            }
            return false;
        }
        //удалить контакт по имени
        public int RC(string name)
        {
            if (name == "" || name == null) return 0;
            int ss = 0;
            for (int i = con.Count - 1; i >= 0; i--)
            {
                if (con[i].Name == name)
                {
                    con.RemoveAt(i);
                    ss++;
                }
            }
            return ss;
        }
        //очистить
        public void Clear()
        {
            con.Clear();
        }
        //кол-во контактов
        public int Count
        {
            get { return con.Count; }
        }
    }
}
