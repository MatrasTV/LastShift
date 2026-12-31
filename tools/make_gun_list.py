# Writes Client/GunList.cs from the game's own presets. Usage: python tools/make_gun_list.py C:/SPT
import json,os,sys
D=(sys.argv[1] if len(sys.argv)>1 else 'C:/SPT')+'/SPT_Runtime/SPT_Data/database/'
items=json.load(open(D+'templates/items.json',encoding='utf-8'))
loc=json.load(open(D+'locales/global/en.json',encoding='utf-8'))
P=json.load(open(D+'globals.json',encoding='utf-8'))['ItemPresets']
byname={p['_name']:p for p in P.values()}
default={p['_encyclopedia']:p for p in P.values() if p.get('_encyclopedia')}
# step -> (name shown, item id or preset name)
G={0:"""TT-33=571a12c42459771f627b58a0;Makarov PM=5448bd6b4bdc2dfc2f8b4569;MP-443 Grach=576a581d2459771e7b1bc4f1;Glock 17=5a7ae0c351dfba0017554310;Colt M1911A1=5e81c3cbac2bb513793cdc75;P226R=56d59856d2720bd8418b456a;Silenced PB=56e0598dd2720bb5668b45a6;PL-15=602a9740da11d6478d5a06dc;Rhino 200DS revolver=624c2e8614da335f1e034d8c;MP-43 double barrel=5580223e4bdc2d1c128b457f;Sawed-off MP-43=64748cb8de82c85eaf0a273a;TOZ-106=5a38e6bac4a2826c6e06d79b;MP-18 single shot=61f7c9e189e6fb1a5e3ea78d;Mosin obrez=@mosin infantry obrez;MTs-255 revolver shotgun=60db29ce99594040e04c4a27""",
1:"""MP-133=54491c4f4bdc2db1078b4568;M870=5a7828548dc32e5a9c28b516;Mossberg 590A1=5e870397991fd70db46995c8;SKS=574d967124597745970e7c94;VPO-215=5de652c31b7e3716273428be;Mosin rifle=5bfd297f0db834001a669119;Beretta M9A3=5cadc190ae921500103bb3b6;Glock 19X=63088377b5cd696784087147;Five-seveN=5d67abc1a4b93614ec50137f;Rhino 50DS revolver=61a4c8884f95bc3b2c5dc96f;USP .45=6193a720f8ee7e52e42109ed;M45A1=5f36a0e5fbf956000b716b65;Desert Eagle .357=669fa409933e898cce0c2166;SR-1MP=59f98b4986f7746f546d2cef;TT with silencer=@TT brunner;Extended Glock 17=@glock extended compensated""",
2:"""Saiga-9=59f9cabd86f7743a10721f46;STM-9=60339954d62c9b14ed777c06;VPO-136=59e6152586f77473dc057aa1;VPO-209=59e6687d86f77411d949b251;VPO-101=5c501a4d2e221602b412b540;ADAR 2-15=5c07c60e0db834002330051f;OP-SKS with scope=@op_sks_sniper;Tactical SKS=@sks_tactical;SVT-40=643ea5b23db6f9f57107d9fd;MP-153=56dee2bdd2720bc8328b4567;MP-155=606dae0ab0e443224b421bb7;Benelli M3=6259b864ebedf17603599e88;Saiga-12K=576165642459773c7a400233;KS-23M=5e848cc2988a8701445df1e8;Breacher M870=@M870_MESA_Tactical_Breacher;Desert Eagle .50=669fa39b48fc9f8db6035a0c;RSh-12 revolver=633ec7c2a6918cb895019c6c;M700=5bfea6e90db834001b7347f3;USP Tactical=@USP Tactical""",
3:"""Kedr=57d14d2524597714373db789;Klin=57f4c844245977379d5c14d1;PPSh-41=5ea03f7400685063ec28bfa8;UZI=66992b349950f5f4cd06029f;UZI PRO=6680304edadb7aa61d00cef0;Vityaz=59984ab886f7743e98271174;MP5=5926bb2186f7744b1c6c6e60;MP5K=5d2f0d8048f0356c925bc3b0;MP9=5e00903ae9dc277128008b87;UMP 45=5fc3e272f8b6a877a729eac5;MPX=58948c8e86f77409493f7266;SR-2M Veresk=62e14904c2699c0ec93adc47;MP7A1=5ba26383d4351e00334c93d9;Stechkin APS=5a17f98cfcdbcb0980087290;Glock 18C=5b1fa9b25acfc40018633c01;AKS-74U=57dc2fa62459775949412633;9A-91=644674a13d52156624001fbc;AA-12 shotgun=66ffa9b66e19cc902401c5e8""",
4:"""AK-74N=5644bd2b4bdc2d3b4c8b4572;AKMS=59ff346386f77477562ff5e2;AKM=59d6088586f774275f37482f;AK-104=5ac66d725acfc43b321d4b60;AK-105=5ac66d9b5acfc4001633997a;AK-12=6499849fc93611967b034949;RD-704=628a60ae6b1d481ff772e9c8;M16A1=68a639748e1fe612970728e9;AUG A1=62e7c4fba689e8c9c50dfc38;G36=623063e994fc3f7b302a9696;M4A1=5447a9cd4bdc2dbd208b4567;SCAR-L=618428466ef05c2ce828f218;MCX .300=5fbcc1d9016cce60e8341ab3;MDR 5.56=5c488a752e221602b412af63;SA58=5b0bbe4e5acfc40dc528a72d;VSK-94=645e0c6b3b381ede770e1cc9;P90=5cc82d76e24e8d00134b4b83;RPK-16=5beed0f50db834001c062b12;Vector 9x19=5fc3f2d5900b1d5091531e57;NL545=68c16b9ab6b75a8a480520a6;SVDS=5c46fbd72e2216398b5a8c9c;AVT-40=6410733d5dd49d77bd07847e""",
5:"""Magpul AK-74N=@AK74MOE;Zenitco AK-74M=@AK74M_zenitco;M4A1 SOPMOD=@M4A1_Sopmod_Block_1;M4A1 SpecOps=@M4A1_SpecOps;M4A1 LVOA=@M4A1_LVOA;M16A1 carbine=@m727_std;Silenced MPX=@mpx_sd_mid_range;MP5 SilentOps=@MP5_SilentOps;MP7 DEVGRU=@MP7_DEVGRU;P90 DEVGRU=@P90_Devgru;Zenit Vityaz=@vityaz_zenit;Kiba's PP-19=@PP19_kiba;G36C=@G36_C;AUG A3 CQB=@AUG_A3_CQB;SR-2M tactical=@SR2M_TAC;AS VAL with Cobra=@AS_Val_Cobra;SR-3M=651450ce0e00edc794068371;SA58 modded=@SA58_AP;Mk47 Mutant=606587252535c57a13424cfd;SCAR-L CQC=@SCARL MK16 CQC;AK-104 T-SAW=@AK104_T-SAW;RPK-style AK-104=@RPKT;Vector .45=5fb64bc92b1b027b1f50bcf2;Automatic Saiga-12=674fe9a75e51f1c47c04ec23;Short RPD=@rpd_short;Velociraptor .300=674d6121c09f69dfb201a888;New Year AKM=@AKM 2017 new year""",
6:"""SAI M4A1=@M4_sai;USASOC M4A1=@M4A1_USASOC1;Block II M4A1=@m4_block_2_customized;Birdeye's M4A1=@birdeye_m4;Hera Arms M4A1=@m4_hera_arms;M16A1 marksman=@mk12mod1_std;Big Pipe's MCX=@bigpipe_mcx;Knight's SCAR-H=@scar_h_knight;Custom SCAR-H=@scar_h_knight_modded;Knight's Mk47=@knight_mk47;Knight's MDR .308=@knight_mdr308;HK 416=5bb2475ed4351e00853264e3;Birdeye's SR-25=@birdeye_sr25;HK G28=@G28 DEFAULT;Birdeye's RSASS=@birdeye_rsass;AS VAL MOD.4=@nb_val_mod4_future_soldier;SPEAR 6.8=@sig_mcx_spear_cqb;ASh-12=5cadfbf7ae92152ac412eeef;PKM Zenit=@PKM_Zenit;PKP Zenit=@PKP_Zenit;M60E6=@m60e6_default;RPD=6513ef33e06849f06c0957ca;AXMC .338=627e14b21713922ded6f2c15;Thermal AKM=@akm_kreb_thermal_silenced"""}
PEN={0:18,1:24,2:30,3:33,4:40,5:46,6:56}
# Volna-R is rubber. By its numbers alone it looks like any other weak buckshot.
RUBBER={'5f647fd3f6e4ab66c82faed6'}
ammo=[i for i,x in items.items() if x['_parent']=='5485a8684bdc2da71d8b4567' and x['_props'].get('Damage') and i not in RUBBER]
A={i:items[i]['_props'] for i in ammo}
def allowed(slots):
    s=set()
    for c in slots or []:
        for f in c['_props'].get('filters',[]): s|=set(f.get('Filter',[]))
    return s
boxes={}
for i,x in items.items():
    if x['_parent']=='543be5cb4bdc2deb348b4568' and 'Prefab' in x['_props']:
        for a in allowed(x['_props'].get('StackSlots')): boxes.setdefault(a,[]).append((x['_props']['StackSlots'][0]['_max_count'],i))
out=[];bad=0;used=set()
for step,txt in G.items():
    for e in txt.replace('\n','').split(';'):
        name,ref=e.split('=')
        p=byname.get(ref[1:]) if ref[0]=='@' else default.get(ref)
        if not p: print('NO PRESET',step,name,ref); bad+=1; continue
        its=p['_items']; root=items[its[0]['_tpl']]; r=root['_props']
        mags=[i for i in its if i.get('slotId')=='mod_magazine']
        miss=[i['_tpl'] for i in its if i['_tpl'] not in items]
        if miss: print('MISSING PART',name,miss); bad+=1
        addmag=None; mode=r['ReloadMode']; chamber=allowed(r.get('Chambers'))
        kind='mag'; cap=0; ok=chamber
        if mags:
            m=items[mags[0]['_tpl']]['_props']; mode2=m.get('ReloadMagType'); 
            cyl=[s for s in m.get('Slots',[]) if s['_name'].startswith('camora')]
            if cyl: kind='cylinder'; cap=len(cyl); ok=allowed(cyl)
            else:
                cap=m['Cartridges'][0]['_max_count']; f=allowed(m['Cartridges']); ok=f&chamber if chamber else f
                if mode!='ExternalMagazine' or mode2!='ExternalMagazine': kind='internal'
        elif mode=='OnlyBarrel': kind='barrel'; cap=len(r.get('Chambers',[]))
        else:
            sl=[x for x in r['Slots'] if x['_name']=='mod_magazine'][0]
            cs=[i for i in allowed([sl]) if i in items and items[i]['_props'].get('Cartridges') and allowed(items[i]['_props']['Cartridges'])&chamber]
            want=95 if 'RPK' in name else 30
            mg=min(cs,key=lambda i:(abs(items[i]['_props']['Cartridges'][0]['_max_count']-want),len(items[i]['_props'].get('ConflictingItems',[])),i))
            kind='mag'; cap=items[mg]['_props']['Cartridges'][0]['_max_count']; ok=allowed(items[mg]['_props']['Cartridges'])&chamber; addmag=mg
        c=[a for a in ok if a in A]
        if not c: print('NO AMMO',name,kind); bad+=1; continue
        t=PEN[step]; shot=r['weapClass']=='shotgun'
        if shot:
            buck=[a for a in c if A[a].get('ProjectileCount',1)>1]
            best=max(buck or c,key=lambda a:(A[a]['PenetrationPower']<=(3 if step<4 else 40), A[a]['PenetrationPower'] if step>=4 else A[a]['Damage']*A[a].get('ProjectileCount',1)*-abs(1)))
        else:
            best=min(c,key=lambda a:(abs(A[a]['PenetrationPower']-t),-A[a]['Damage']))
        # The 23 mm has only three rounds, so it gets its strongest buckshot, Shrapnel-10.
        if A[best].get('Caliber')=='Caliber23x75': best='5e85a9a6eacf8c039e4e2ac1'
        b=sorted(boxes.get(best,[]))
        box=b[0][1] if b else None
        used.add((best,box))
        out.append((step,name,p['_id'],best,kind,cap,r['weapClass'],loc.get(best+' ShortName'),A[best]['PenetrationPower'],A[best]['Damage'],'/'.join(r['weapFireType']),box,mode,addmag,its[0]['_tpl']))
for o in out:
    if o[-2]: print(*o,sep=' | ')
print(len(out),'guns, bad',bad,'no box',[loc.get(a+' ShortName') for a,b in used if not b])

anybox={}
for o in out:
    if o[11]: anybox.setdefault(o[6],o[11])
def q(x): return 'null' if x is None else '"'+x+'"'
L=[]
for o in out:
    step,name,pid,am,kind,cap,wc,_,_,_,_,box,_,mg,tpl=o
    # The sawed-off is a shotgun, but goes in the holster.
    pistol='true' if wc=='pistol' or tpl=='64748cb8de82c85eaf0a273a' else 'false'
    n=3 if kind!='mag' else (1 if cap>=95 else 2 if cap>=45 else 3 if cap>=20 else 5)
    if kind!='mag': n=0
    L.append(f'        new({step}, "{name}", "{tpl}", "{pid}", "{am}", "{box or anybox["shotgun"]}", {n}, {pistol}, {q(mg)})')
open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','Client','GunList.cs'),'w',encoding='utf-8',newline='\n').write("""namespace LastShift;

/// <param name="Step">How far into the run it is offered, from 0.</param>
/// <param name="Preset">The build, as the game's own list of presets has it.</param>
/// <param name="Box">The ammo pack that enemies drop for it.</param>
/// <param name="Spares">Extra magazines, or 0 for a gun that is fed with loose rounds.</param>
/// <param name="Magazine">For the builds that come without one.</param>
internal sealed record Gun(int Step, string Name, string Item, string Preset, string Ammo, string Box, int Spares, bool Pistol = false, string Magazine = null);

/// <summary>Made from the game's data by a script that checks that every magazine takes the ammo.</summary>
internal static class GunList
{
    public static readonly Gun[] All =
    {
"""+",\n".join(L)+"""
    };
}
""")
