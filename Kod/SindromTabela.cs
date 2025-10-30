using System;
using System.Collections.Generic;

namespace Kod
{
    public static class SindromTabela
    {
        public struct Info { public int error; public int weight; }

        public static Dictionary<int,Info> NapraviTabeluMinimalnihKorektora(GF2Matrica H)
        {
            int n=H.Kolone; var dict=new Dictionary<int,Info>(); int total=1<<n;
            for(int e=0;e<total;e++)
            {
                int syn=H.Hx(e); int w=Popcount(e);
                if(!dict.TryGetValue(syn, out var cur) || w<cur.weight)
                    dict[syn]=new Info{error=e,weight=w};
            }
            return dict;
        }

        static int Popcount(int x){ int c=0; while(x!=0){ x&=x-1; c++; } return c; }
    }
}
