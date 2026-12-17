using UnityEngine;
namespace Renegade.Cultivation {
[RequireComponent(typeof(CultivationInventory),typeof(RestrictionMastery))]
public sealed class RestrictionAnalysis:MonoBehaviour {
[SerializeField] private bool playerInput;
private PlacedFormation target;
private int[] links,angles,solution;
public bool IsAnalyzing => target != null;
private Vector2 scroll;
private float nextAction;
private string feedback="";
private CultivationInventory Inventory=>GetComponent<CultivationInventory>();
public bool Begin(PlacedFormation formation){
if(target!=null||formation==null||!formation.CanAnalyze(Inventory))return false;
target=formation;int n=3+formation.Complexity*2;links=new int[n];angles=new int[n];solution=new int[n];
var random=new System.Random(formation.GetEntityId().GetHashCode());
for(int i=0;i<n;i++){links[i]=random.Next(1,4);angles[i]=random.Next(0,4);solution[i]=((i==0?0:solution[i-1])+links[i])%4;}
feedback="Trace the flow from the source.";return true;}
public bool IsSolved(PlacedFormation formation){if(target!=formation||angles==null)return false;for(int i=0;i<angles.Length;i++)if(angles[i]!=solution[i])return false;return true;}
private void Update(){if(target!=null&&!target.CanAnalyze(Inventory))target=null;if(!playerInput)return;if(GameInput.GetKeyDown(KeyCode.Escape))target=null;if(GameInput.GetKeyDown(KeyCode.R)&&target==null){PlacedFormation nearest=null;float best=float.MaxValue;foreach(var f in PlacedFormation.Detected(this,true)){float d=Vector3.Distance(transform.position,f.transform.position);if(f.CanAnalyze(Inventory)&&d<best){nearest=f;best=d;}}if(nearest!=null)Begin(nearest);}}
private void OnGUI(){if(!playerInput||target==null)return;GUILayout.BeginArea(new Rect(20,40,Mathf.Min(440,Screen.width-40),Screen.height-60),GUI.skin.box);
GUILayout.Label("Restriction analysis | complexity "+target.Complexity);
GUILayout.Label("Each rune rotates clockwise from the previous rune by its flow value. Source = 0.");
scroll=GUILayout.BeginScrollView(scroll);
for(int i=0;i<angles.Length;i++){GUILayout.BeginHorizontal();GUILayout.Label("Rune "+(i+1)+" | flow +"+links[i]+" | orientation "+angles[i]);if(GUILayout.Button("Rotate",GUILayout.Width(75))&&Time.time>=nextAction){angles[i]=(angles[i]+1)%4;nextAction=Time.time+Mathf.Max(.08f,.5f-.05f*RestrictionMastery.Of(this));}GUILayout.EndHorizontal();}
GUILayout.EndScrollView();
if(IsSolved(target)){if(GUILayout.Button("Memorize"))feedback=GetComponent<RestrictionKnowledge>()?.Memorize(this,target)==true?"Memorized":"Blueprint unavailable in catalog";if(GUILayout.Button("Open safe passage"))feedback=target.OpenPassage(this,Inventory)?"Safe for 30 seconds":"Failed";}
if(GUILayout.Button("Test circuit")){if(IsSolved(target)){if(target.FinishAnalysis(this,Inventory))target=null;}else feedback="Flow is inconsistent. Recheck the rune sequence.";}
if(target!=null&&target.IsAutonomous&&IsSolved(target)&&GUILayout.Button("Take control")){if(target.TakeControl(this,Inventory)){Inventory.GetComponent<RestrictionArchive>()?.Track(target);target=null;}}
GUILayout.Label(feedback);if(GUILayout.Button("Leave analysis"))target=null;GUILayout.EndArea();}
}}