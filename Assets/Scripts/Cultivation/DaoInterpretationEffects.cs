using System;
using UnityEngine;
namespace Renegade.Cultivation {
public static class DaoInterpretationEffects {
public static bool Resolve(string id,string interpretation,out DomainEffect effect){
var entry=DomainCatalog.Find(id);int index=entry==null?-1:Array.IndexOf(entry.Interpretations,interpretation);
DomainEffect[] choices;
switch(id){
case "life_death": choices=new[]{DomainEffect.Regrowth,DomainEffect.Decay};break;
case "cause_effect": choices=new[]{DomainEffect.Retribution,DomainEffect.Equalize};break;
case "time": choices=new[]{DomainEffect.Foresight,DomainEffect.Slow};break;
case "truth_illusion": choices=new[]{DomainEffect.Cleanse,DomainEffect.Confusion};break;
case "nothingness": choices=new[]{DomainEffect.Suppression,DomainEffect.Forget};break;
case "slaughter": choices=new[]{DomainEffect.Fear,DomainEffect.Bleed};break;
case "sovereignty": choices=new[]{DomainEffect.Pressure,DomainEffect.Resolve};break;
case "defiance": choices=new[]{DomainEffect.Resolve,DomainEffect.Cleanse};break;
case "protection": choices=new[]{DomainEffect.Barrier,DomainEffect.Armor};break;
case "solitude": choices=new[]{DomainEffect.Foresight,DomainEffect.MentalGuard};break;
case "fire": choices=new[]{DomainEffect.Cleanse,DomainEffect.Burn,DomainEffect.Barrier,DomainEffect.Renewal,DomainEffect.SoulDrain};break;
case "lightning": choices=new[]{DomainEffect.Haste,DomainEffect.Shock};break;
case "ice": choices=new[]{DomainEffect.Freeze,DomainEffect.Slow};break;
case "water": choices=new[]{DomainEffect.Haste,DomainEffect.Recovery};break;
case "wind": choices=new[]{DomainEffect.Haste,DomainEffect.Pierce};break;
case "earth": choices=new[]{DomainEffect.Armor,DomainEffect.Endurance};break;
case "stars": choices=new[]{DomainEffect.Radiance,DomainEffect.SoulDrain};break;
case "nature": choices=new[]{DomainEffect.Regrowth,DomainEffect.Renewal};break;
case "sword": choices=new[]{DomainEffect.Pierce,DomainEffect.Bleed};break;
case "soul": choices=new[]{DomainEffect.Foresight,DomainEffect.MentalGuard};break;
case "blood": choices=new[]{DomainEffect.Recovery,DomainEffect.BloodDrain};break;
case "dreams": choices=new[]{DomainEffect.Sleep,DomainEffect.Confusion};break;
case "fear": choices=new[]{DomainEffect.Fear,DomainEffect.Resolve};break;
case "destruction": choices=new[]{DomainEffect.Decay,DomainEffect.Fracture};break;
case "creation": choices=new[]{DomainEffect.Barrier,DomainEffect.Repair};break;
case "space": choices=new[]{DomainEffect.Displace,DomainEffect.Haste};break;
case "eternity": choices=new[]{DomainEffect.Endurance,DomainEffect.Renewal};break;
case "balance": choices=new[]{DomainEffect.Equalize,DomainEffect.Cleanse};break;
case "freedom": choices=new[]{DomainEffect.Cleanse,DomainEffect.Haste};break;
case "destiny": choices=new[]{DomainEffect.Equalize,DomainEffect.Foresight};break;
case "forgetting": choices=new[]{DomainEffect.Forget,DomainEffect.MentalGuard};break;
case "suffering": choices=new[]{DomainEffect.PainPower,DomainEffect.Endurance};break;
case "silence": choices=new[]{DomainEffect.MentalGuard,DomainEffect.Silence};break;
case "reincarnation": choices=new[]{DomainEffect.Renewal,DomainEffect.Regrowth};break;
case "passing": choices=new[]{DomainEffect.Wither,DomainEffect.Slow};break;
default:return DomainCombat.TryEffect(id,out effect);}
if(index<0||index>=choices.Length)return DomainCombat.TryEffect(id,out effect);effect=choices[index];return true;}
public static bool Beneficial(DomainEffect e){switch(e){case DomainEffect.Resolve:case DomainEffect.Barrier:case DomainEffect.MentalGuard:case DomainEffect.Recovery:case DomainEffect.Haste:case DomainEffect.Armor:case DomainEffect.Regrowth:case DomainEffect.Repair:case DomainEffect.Endurance:case DomainEffect.Cleanse:case DomainEffect.Foresight:case DomainEffect.PainPower:case DomainEffect.Renewal:return true;default:return false;}}
}}
