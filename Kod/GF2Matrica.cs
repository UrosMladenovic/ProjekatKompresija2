using System;
using System.Collections.Generic;
using System.Linq;

namespace Kod
{
    public sealed class GF2Matrica
    {
        public int Redovi { get; }
        public int Kolone { get; }
        private readonly bool[,] a;

        public GF2Matrica(int m, int n){ Redovi=m; Kolone=n; a=new bool[m,n]; }
        public bool this[int r,int c]{ get=>a[r,c]; set=>a[r,c]=value; }

        public GF2Matrica Kopija(){ var M=new GF2Matrica(Redovi,Kolone); Array.Copy(a,M.a,a.Length); return M; }

        public int RednaTezina(int r){ int s=0; for(int c=0;c<Kolone;c++) if(a[r,c]) s++; return s; }
        public int KolonskaTezina(int c){ int s=0; for(int r=0;r<Redovi;r++) if(a[r,c]) s++; return s; }

        public int Hx(int maska)
        {
            int syn=0;
            for(int r=0;r<Redovi;r++)
            {
                int par=0;
                for(int c=0;c<Kolone;c++)
                    if(a[r,c] && ((maska>>c)&1)==1) par^=1;
                if(par==1) syn|=(1<<r);
            }
            return syn;
        }

        public (int rank, List<int> nullBazis) RangINullBazis()
        {
            var M=Kopija(); int m=Redovi,n=Kolone,r=0; var pivK=new List<int>();
            for(int c=0;c<n && r<m;c++)
            {
                int piv=-1; for(int i=r;i<m;i++) if(M[i,c]){piv=i;break;}
                if(piv==-1) continue;
                if(piv!=r){ for(int j=c;j<n;j++){ bool t=M[r,j]; M[r,j]=M[piv,j]; M[piv,j]=t; } }
                for(int i=0;i<m;i++) if(i!=r && M[i,c]) for(int j=c;j<n;j++) M[i,j]^=M[r,j];
                pivK.Add(c); r++;
            }
            int rank=r;
            var freeCols=Enumerable.Range(0,n).Where(c=>!pivK.Contains(c)).ToList();
            var bazis=new List<int>();
            foreach(var fc in freeCols)
            {
                int v=0; v|=(1<<fc);
                for(int i=0;i<rank;i++){ int pc=pivK[i]; if(M[i,fc]) v|=(1<<pc); }
                bazis.Add(v);
            }
            return (rank,bazis);
        }
    }
}
