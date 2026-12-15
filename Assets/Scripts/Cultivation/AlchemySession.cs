using UnityEngine;
namespace Renegade.Cultivation {
[RequireComponent(typeof(CultivationInventory))]
public sealed class AlchemySession:MonoBehaviour {
public float Heat {get;private set;}
public float Quality {get;private set;}
public float Progress {get;private set;}
public CultivationContent Recipe {get;private set;}
public bool Begin(CultivationContent recipe) {
if(Recipe!=null || recipe==null || recipe.kind!=ContentKind.Recipe || !GetComponent<CultivationInventory>().Knows(recipe))return false;
Recipe=recipe; Heat=.5f; Quality=1; Progress=0; return true;
}
public void AdjustHeat(float delta){if(Recipe!=null)Heat=Mathf.Clamp01(Heat+delta);}
private void Update(){
if(Recipe==null)return;
float dt=Time.deltaTime;
Quality=Mathf.Clamp01(Quality-Mathf.Max(0,Mathf.Abs(Heat-.55f)-.15f)*dt*.2f);
Progress=Mathf.Clamp01(Progress+dt*.05f);
}
public bool Finish(){
if(Recipe==null || Progress<1)return false;
var recipe=Recipe; Recipe=null;
return Quality>=.4f && GetComponent<CultivationInventory>().Craft(recipe);
}
public void Cancel(){Recipe=null;}
}}
