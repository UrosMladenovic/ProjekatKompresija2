using System;
using System.Collections.Generic;
using System.Linq;

namespace Kod
{
    public static class GallagerB
    {
        private static (List<int>[] Nbit, List<int>[] Nchk) Susedstva(GF2Matrica H)
        {
            int m=H.Redovi,n=H.Kolone;
            var Nbit=new List<int>[n]; var Nchk=new List<int>[m];
            for(int i=0;i<n;i++) Nbit[i]=new List<int>();
            for(int i=0;i<m;i++) Nchk[i]=new List<int>();
            for(int r=0;r<m;r++) for(int c=0;c<n;c++) if(H[r,c]){ Nbit[c].Add(r); Nchk[r].Add(c); }
            return (Nbit,Nchk);
        }

        public static bool Dekodiraj(GF2Matrica H, int primljenoMask, int maxIter, double th0, double th1)
        {
            int n=H.Kolone,m=H.Redovi;
            var (Nbit,Nchk)=Susedstva(H);
            var b2c=new Dictionary<(int,int),bool>();
            var c2b=new Dictionary<(int,int),bool>();

            for(int v=0; v<n; v++)
            {
                bool yv = ((primljenoMask>>v)&1)==1;
                foreach(var u in Nbit[v]) b2c[(v,u)]=yv;
            }
            bool[] odluka=new bool[n];

            for(int it=0; it<maxIter; it++)
            {
                // check -> bit
                for(int u=0; u<m; u++)
                {
                    foreach(var v in Nchk[u])
                    {
                        int par=0;
                        foreach(var w in Nchk[u]) if(w!=v) par^= b2c[(w,u)] ? 1:0;
                        c2b[(u,v)]=(par==1);
                    }
                }
                // bit odluke
                for(int v=0; v<n; v++)
                {
                    int ones=0,deg=Nbit[v].Count;
                    foreach(var u in Nbit[v]) if(c2b[(u,v)]) ones++;
                    double fr=deg==0?0: (double)ones/deg;
                    bool yv=((primljenoMask>>v)&1)==1;
                    bool nov=yv;
                    if(fr>th1) nov=true;
                    else if(fr<th0) nov=false;
                    odluka[v]=nov;
                }
                int sindrom=H.Hx(Mask(odluka));
                if(sindrom==0) return true;
                for(int v=0; v<n; v++) foreach(var u in Nbit[v]) b2c[(v,u)]=odluka[v];
            }
            return false;
        }

        public static int NadjiMinimalnuNeispravljivuGresku(GF2Matrica H, int maxIter, double th0, double th1, out int maskaGreske)
        {
            int n=H.Kolone;
            for(int w=1; w<=n; w++)
            {
                var idx=Enumerable.Range(0,n).ToArray();
                foreach(var comb in Kombinacije(idx,w))
                {
                    int e=0; foreach(var i in comb) e|=(1<<i);
                    if(!Dekodiraj(H,e,maxIter,th0,th1)){ maskaGreske=e; return w; }
                }
            }
            maskaGreske=0; return -1;
        }

        static IEnumerable<int[]> Kombinacije(int[] arr, int k)
        {
            int n=arr.Length; var ind=new int[k];
            for(int i=0;i<k;i++) ind[i]=i;
            while(true)
            {
                var res=new int[k];
                for(int i=0;i<k;i++) res[i]=arr[ind[i]];
                yield return res;
                int i2=k-1;
                while(i2>=0 && ind[i2]==n-k+i2) i2--;
                if(i2<0) break;
                ind[i2]++;
                for(int j=i2+1;j<k;j++) ind[j]=ind[j-1]+1;
            }
        }
        static int Mask(bool[] b){ int m=0; for(int i=0;i<b.Length;i++) if(b[i]) m|=(1<<i); return m; }
    }
}
