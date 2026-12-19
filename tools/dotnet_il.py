#!/usr/bin/env python3
"""Small dependency-free .NET metadata/IL inspector for legacy AGV assemblies."""

import argparse
import struct


def u16(b, o): return struct.unpack_from("<H", b, o)[0]
def u32(b, o): return struct.unpack_from("<I", b, o)[0]
def u64(b, o): return struct.unpack_from("<Q", b, o)[0]


CODED = {
    "TypeDefOrRef": (2, [2, 1, 27]),
    "HasConstant": (2, [4, 8, 23]),
    "HasCustomAttribute": (5, [6, 4, 1, 2, 8, 9, 10, 0, 14, 23, 20, 17, 26, 27, 32, 35, 38, 39, 40, 42, 44, 43]),
    "HasFieldMarshal": (1, [4, 8]),
    "HasDeclSecurity": (2, [2, 6, 32]),
    "MemberRefParent": (3, [2, 1, 26, 6, 27]),
    "HasSemantics": (1, [20, 23]),
    "MethodDefOrRef": (1, [6, 10]),
    "MemberForwarded": (1, [4, 6]),
    "Implementation": (2, [38, 35, 39]),
    "CustomAttributeType": (3, [None, None, 6, 10, None]),
    "ResolutionScope": (2, [0, 26, 35, 1]),
    "TypeOrMethodDef": (1, [2, 6]),
}


SCHEMAS = {
    0: ["u2", "str", "guid", "guid", "guid"],
    1: ["ResolutionScope", "str", "str"],
    2: ["u4", "str", "str", "TypeDefOrRef", "idx:4", "idx:6"],
    3: ["idx:4"], 4: ["u2", "str", "blob"], 5: ["idx:6"],
    6: ["u4", "u2", "u2", "str", "blob", "idx:8"],
    7: ["idx:8"], 8: ["u2", "u2", "str"],
    9: ["idx:2", "TypeDefOrRef"], 10: ["MemberRefParent", "str", "blob"],
    11: ["u2", "HasConstant", "blob"], 12: ["HasCustomAttribute", "CustomAttributeType", "blob"],
    13: ["HasFieldMarshal", "blob"], 14: ["u2", "HasDeclSecurity", "blob"],
    15: ["u2", "u4", "idx:2"], 16: ["u4", "idx:4"], 17: ["blob"],
    18: ["idx:2", "idx:20"], 19: ["idx:20"], 20: ["u2", "str", "TypeDefOrRef"],
    21: ["idx:2", "idx:23"], 22: ["idx:23"], 23: ["u2", "str", "blob"],
    24: ["u2", "idx:6", "HasSemantics"], 25: ["idx:2", "MethodDefOrRef", "MethodDefOrRef"],
    26: ["str"], 27: ["blob"], 28: ["u2", "MemberForwarded", "str", "idx:26"],
    29: ["u4", "idx:4"], 30: ["u4", "u4"], 31: ["u4"],
    32: ["u4", "u2", "u2", "u2", "u2", "u4", "blob", "str", "str"],
    33: ["u4"], 34: ["u4", "u4", "u4"],
    35: ["u2", "u2", "u2", "u2", "u4", "blob", "str", "str", "blob"],
    36: ["u4", "idx:35"], 37: ["u4", "u4", "u4", "idx:35"],
    38: ["u4", "str", "blob"], 39: ["u4", "u4", "str", "str", "Implementation"],
    40: ["u4", "u4", "str", "Implementation"], 41: ["idx:2", "idx:2"],
    42: ["u2", "u2", "TypeOrMethodDef", "str"], 43: ["MethodDefOrRef", "blob"],
    44: ["idx:42", "TypeDefOrRef"],
}


OPS = {
    0x00:("nop",0), 0x02:("ldarg.0",0), 0x03:("ldarg.1",0), 0x04:("ldarg.2",0), 0x05:("ldarg.3",0),
    0x06:("ldloc.0",0), 0x07:("ldloc.1",0), 0x08:("ldloc.2",0), 0x09:("ldloc.3",0),
    0x0a:("stloc.0",0), 0x0b:("stloc.1",0), 0x0c:("stloc.2",0), 0x0d:("stloc.3",0),
    0x0e:("ldarg.s",1), 0x0f:("ldarga.s",1), 0x10:("starg.s",1), 0x11:("ldloc.s",1), 0x12:("ldloca.s",1), 0x13:("stloc.s",1),
    0x14:("ldnull",0), 0x15:("ldc.i4.m1",0), 0x16:("ldc.i4.0",0), 0x17:("ldc.i4.1",0), 0x18:("ldc.i4.2",0),
    0x19:("ldc.i4.3",0), 0x1a:("ldc.i4.4",0), 0x1b:("ldc.i4.5",0), 0x1c:("ldc.i4.6",0), 0x1d:("ldc.i4.7",0), 0x1e:("ldc.i4.8",0),
    0x1f:("ldc.i4.s",-1), 0x20:("ldc.i4",4), 0x21:("ldc.i8",8), 0x22:("ldc.r4",4), 0x23:("ldc.r8",8),
    0x25:("dup",0), 0x26:("pop",0), 0x28:("call",4), 0x2a:("ret",0),
    0x2b:("br.s",-1), 0x2c:("brfalse.s",-1), 0x2d:("brtrue.s",-1),
    0x2e:("beq.s",-1), 0x2f:("bge.s",-1), 0x30:("bgt.s",-1), 0x31:("ble.s",-1), 0x32:("blt.s",-1),
    0x33:("bne.un.s",-1), 0x34:("bge.un.s",-1), 0x35:("bgt.un.s",-1), 0x36:("ble.un.s",-1), 0x37:("blt.un.s",-1),
    0x38:("br",4), 0x39:("brfalse",4), 0x3a:("brtrue",4), 0x3b:("beq",4), 0x3c:("bge",4), 0x3d:("bgt",4), 0x3e:("ble",4), 0x3f:("blt",4),
    0x40:("bne.un",4), 0x41:("bge.un",4), 0x42:("bgt.un",4), 0x43:("ble.un",4), 0x44:("blt.un",4),
    0x46:("ldind.i1",0), 0x47:("ldind.u1",0), 0x48:("ldind.i2",0), 0x49:("ldind.u2",0), 0x4a:("ldind.i4",0),
    0x4b:("ldind.u4",0), 0x4c:("ldind.i8",0), 0x4d:("ldind.i",0), 0x4e:("ldind.r4",0), 0x4f:("ldind.r8",0), 0x50:("ldind.ref",0),
    0x51:("stind.ref",0), 0x52:("stind.i1",0), 0x53:("stind.i2",0), 0x54:("stind.i4",0), 0x55:("stind.i8",0), 0x56:("stind.r4",0), 0x57:("stind.r8",0),
    0x58:("add",0), 0x59:("sub",0), 0x5a:("mul",0), 0x5b:("div",0), 0x5c:("div.un",0), 0x5d:("rem",0), 0x5e:("rem.un",0),
    0x5f:("and",0), 0x60:("or",0), 0x61:("xor",0), 0x62:("shl",0), 0x63:("shr",0), 0x64:("shr.un",0), 0x65:("neg",0), 0x66:("not",0),
    0x67:("conv.i1",0), 0x68:("conv.i2",0), 0x69:("conv.i4",0), 0x6a:("conv.i8",0), 0x6b:("conv.r4",0), 0x6c:("conv.r8",0), 0x6d:("conv.u4",0), 0x6e:("conv.u8",0),
    0x6f:("callvirt",4), 0x70:("cpobj",4), 0x71:("ldobj",4), 0x72:("ldstr",4), 0x73:("newobj",4), 0x74:("castclass",4), 0x75:("isinst",4),
    0x76:("conv.r.un",0), 0x79:("unbox",4), 0x7a:("throw",0), 0x7b:("ldfld",4), 0x7c:("ldflda",4), 0x7d:("stfld",4),
    0x7e:("ldsfld",4), 0x7f:("ldsflda",4), 0x80:("stsfld",4), 0x81:("stobj",4),
    0x8c:("box",4), 0x8d:("newarr",4), 0x8e:("ldlen",0), 0x8f:("ldelema",4),
    0x90:("ldelem.i1",0), 0x91:("ldelem.u1",0), 0x92:("ldelem.i2",0), 0x93:("ldelem.u2",0), 0x94:("ldelem.i4",0),
    0x95:("ldelem.u4",0), 0x96:("ldelem.i8",0), 0x97:("ldelem.i",0), 0x98:("ldelem.r4",0), 0x99:("ldelem.r8",0), 0x9a:("ldelem.ref",0),
    0x9b:("stelem.i",0), 0x9c:("stelem.i1",0), 0x9d:("stelem.i2",0), 0x9e:("stelem.i4",0), 0x9f:("stelem.i8",0),
    0xa0:("stelem.r4",0), 0xa1:("stelem.r8",0), 0xa2:("stelem.ref",0), 0xa3:("ldelem",4), 0xa4:("stelem",4), 0xa5:("unbox.any",4),
    0xd0:("ldtoken",4), 0xd1:("conv.u2",0), 0xd2:("conv.u1",0), 0xd3:("conv.i",0),
    0xd6:("add.ovf",0), 0xd7:("add.ovf.un",0), 0xd8:("mul.ovf",0), 0xd9:("mul.ovf.un",0), 0xda:("sub.ovf",0), 0xdb:("sub.ovf.un",0),
    0xdc:("endfinally",0), 0xdd:("leave",4), 0xde:("leave.s",-1), 0xdf:("stind.i",0), 0xe0:("conv.u",0),
}

OPS2 = {0x01:("ceq",0),0x02:("cgt",0),0x03:("cgt.un",0),0x04:("clt",0),0x05:("clt.un",0),
        0x06:("ldftn",4),0x07:("ldvirtftn",4),0x09:("ldarg",2),0x0a:("ldarga",2),0x0b:("starg",2),
        0x0c:("ldloc",2),0x0d:("ldloca",2),0x0e:("stloc",2),0x11:("endfilter",0),0x12:("unaligned.",1),
        0x13:("volatile.",0),0x14:("tail.",0),0x15:("initobj",4),0x16:("constrained.",4),0x17:("cpblk",0),
        0x18:("initblk",0),0x1a:("rethrow",0),0x1c:("sizeof",4),0x1d:("refanytype",0),0x1e:("readonly.",0)}


class Assembly:
    def __init__(self, path):
        self.data = open(path, "rb").read(); self.sections=[]; self.rows={}; self.toff={}
        pe=u32(self.data,0x3c); coff=pe+4; nsec=u16(self.data,coff+2); opt=coff+20; magic=u16(self.data,opt)
        dd=opt+(96 if magic==0x10b else 112); clr_rva=u32(self.data,dd+14*8)
        sec=opt+u16(self.data,coff+16)
        for i in range(nsec):
            o=sec+i*40; self.sections.append((u32(self.data,o+12),u32(self.data,o+8),u32(self.data,o+20),u32(self.data,o+16)))
        clr=self.rva(clr_rva); meta_rva=u32(self.data,clr+8); m=self.rva(meta_rva)
        assert self.data[m:m+4]==b"BSJB"; verlen=u32(self.data,m+12); p=(m+16+verlen+3)&~3
        p+=2; streams=u16(self.data,p); p+=2; bases={}
        for _ in range(streams):
            off=u32(self.data,p); size=u32(self.data,p+4); q=p+8; e=self.data.index(0,q); name=self.data[q:e].decode(); p=(e+4)&~3
            bases[name]=(m+off,size)
        self.strings=bases["#Strings"][0]; self.us=bases.get("#US",(0,0))[0]; self.blob=bases["#Blob"][0]
        t=bases.get("#~",bases.get("#-"))[0]; heaps=self.data[t+6]; valid=u64(self.data,t+8); p=t+24
        for i in range(64):
            if valid>>i&1: self.rows[i]=u32(self.data,p); p+=4
        self.ss=4 if heaps&1 else 2; self.gs=4 if heaps&2 else 2; self.bs=4 if heaps&4 else 2
        for i in range(64):
            if valid>>i&1: self.toff[i]=p; p+=self.rows[i]*self.row_size(i)
        self.types=[]; self.typerefs=[]; self.methods=[]; self.memberrefs=[]
        for i in range(1,self.rows.get(1,0)+1):
            r=self.row(1,i); self.typerefs.append((self.string(r[2])+"."+self.string(r[1])).strip("."))
        for i in range(1,self.rows.get(6,0)+1):
            r=self.row(6,i); self.methods.append({"rid":i,"rva":r[0],"name":self.string(r[3])})
        for i in range(1,self.rows.get(2,0)+1):
            r=self.row(2,i); self.types.append({"rid":i,"name":self.string(r[1]),"ns":self.string(r[2]),"mstart":r[5]})
        for i,tv in enumerate(self.types): tv["mend"]=(self.types[i+1]["mstart"] if i+1<len(self.types) else len(self.methods)+1)
        for tv in self.types:
            owner=(tv["ns"]+"."+tv["name"]).strip(".")
            for rid in range(tv["mstart"],tv["mend"]): self.methods[rid-1]["owner"]=owner
        for i in range(1,self.rows.get(10,0)+1):
            r=self.row(10,i); self.memberrefs.append((self.member_parent(r[0]),self.string(r[1])))

    def rva(self,r):
        for va,vs,raw,rs in self.sections:
            if va<=r<va+max(vs,rs): return raw+r-va
        raise ValueError(hex(r))
    def idx_size(self,t): return 2 if self.rows.get(t,0)<65536 else 4
    def coded_size(self,n):
        bits,tabs=CODED[n]; mx=max((self.rows.get(t,0) for t in tabs if t is not None),default=0)
        return 2 if mx < (1 << (16-bits)) else 4
    def col_size(self,c):
        if c=="u2": return 2
        if c=="u4": return 4
        if c=="str": return self.ss
        if c=="guid": return self.gs
        if c=="blob": return self.bs
        if c.startswith("idx:"): return self.idx_size(int(c[4:]))
        return self.coded_size(c)
    def row_size(self,t): return sum(self.col_size(c) for c in SCHEMAS.get(t,[]))
    def row(self,t,rid):
        p=self.toff[t]+(rid-1)*self.row_size(t); out=[]
        for c in SCHEMAS[t]:
            n=self.col_size(c); out.append(int.from_bytes(self.data[p:p+n],"little")); p+=n
        return out
    def string(self,i):
        if not i:return ""
        p=self.strings+i; e=self.data.index(0,p); return self.data[p:e].decode("utf-8","replace")
    def member_parent(self,v):
        tag=v&7; rid=v>>3
        if tag==0 and 0<rid<=len(self.types):
            t=self.types[rid-1]; return (t["ns"]+"."+t["name"]).strip(".")
        if tag==1 and 0<rid<=len(self.typerefs): return self.typerefs[rid-1]
        if tag==3 and 0<rid<=len(self.methods): return self.methods[rid-1].get("owner","")
        return "?"
    def token(self,v):
        table=v>>24; rid=v&0xffffff
        if table==6 and 0<rid<=len(self.methods):
            m=self.methods[rid-1]; return "method "+m.get("owner","")+"."+m["name"]
        if table==10 and 0<rid<=len(self.memberrefs):
            owner,name=self.memberrefs[rid-1]; return "member "+owner+"."+name
        if table==4 and rid: return "field "+self.string(self.row(4,rid)[1])
        if table==0x70: return "string"
        return f"token 0x{v:08x}"
    def body(self,m):
        if not m["rva"]: return b""
        p=self.rva(m["rva"]); b=self.data[p]
        if b&3==2: n=b>>2; return self.data[p+1:p+1+n]
        h=u16(self.data,p); hs=(h>>12)*4; n=u32(self.data,p+4); return self.data[p+hs:p+hs+n]
    def disasm(self,code):
        p=0
        while p<len(code):
            start=p; op=code[p]; p+=1
            if op==0xfe:
                sub=code[p];p+=1; name,n=OPS2.get(sub,(f"fe.{sub:02x}",0))
            else:name,n=OPS.get(op,(f"op.{op:02x}",0))
            if n==-1: val=struct.unpack_from("<b",code,p)[0]; p+=1; arg=str(val)
            elif n:
                raw=code[p:p+n];p+=n
                if n==4 and name in {"call","callvirt","newobj","ldfld","ldflda","stfld","ldsfld","ldsflda","stsfld","ldstr","box","newarr","castclass","isinst","ldtoken","initobj","constrained."}: arg=self.token(int.from_bytes(raw,"little"))
                elif name=="ldc.r4": arg=str(struct.unpack("<f",raw)[0])
                elif name=="ldc.r8": arg=str(struct.unpack("<d",raw)[0])
                else: arg=str(int.from_bytes(raw,"little",signed=name in {"ldc.i4","ldc.i8"}))
            else:arg=""
            yield start,name,arg

    def selected(self,pattern):
        p=pattern.lower()
        for t in self.types:
            fullname=(t["ns"]+"."+t["name"]).strip(".")
            for rid in range(t["mstart"],t["mend"]):
                m=self.methods[rid-1]
                if p in (fullname+"."+m["name"]).lower(): yield fullname,m


def main():
    ap=argparse.ArgumentParser();ap.add_argument("assembly");ap.add_argument("pattern",nargs="?",default="")
    a=Assembly(ap.parse_args().assembly); args=ap.parse_args()
    for typ,m in a.selected(args.pattern):
        print(f"\n## {typ}.{m['name']} RVA=0x{m['rva']:x}")
        for off,op,arg in a.disasm(a.body(m)): print(f"{off:04x}: {op:<16} {arg}")
if __name__=="__main__": main()
