using UnityEngine;
namespace Renegade.Cultivation {
[RequireComponent(typeof(MeditationController),typeof(CultivatorLifespan))]
public sealed class SeclusionSession:MonoBehaviour {
[SerializeField] private bool playerInput;
private double remaining;
public bool Begin(float years){var med=GetComponent<MeditationController>();var life=GetComponent<CultivatorLifespan>();if(!med.IsMeditating||WorldCultivationClock.Instance==null||years<=0||float.IsNaN(years)||float.IsInfinity(years)||years>=life.MaximumAge-life.Age)return false;remaining=years;return true;}
private void Update(){if(remaining<=0)return;var med=GetComponent<MeditationController>();var clock=WorldCultivationClock.Instance;if(!med.IsMeditating||clock==null||GetComponent<CultivationProgression>().CanAttemptBreakthrough||GetComponent<MajorBreakthroughTrial>()?.IsRunning==true){remaining=0;return;}double step=System.Math.Min(remaining,Time.deltaTime*2);clock.Advance(step);remaining-=step;if(remaining<=0)clock.Save();}
private void OnGUI(){if(!playerInput||!GetComponent<MeditationController>().IsMeditating||GetComponent<SeaOfMemories>()?.IsInside==true)return;GUILayout.BeginArea(new Rect(10,Screen.height-150,210,140),GUI.skin.box);if(remaining>0){GUILayout.Label("Years remaining: "+remaining.ToString("F1"));if(GUILayout.Button("End seclusion"))remaining=0;}else{if(GUILayout.Button("One year"))Begin(1);if(GUILayout.Button("Ten years"))Begin(10);if(GUILayout.Button("One century"))Begin(100);}GUILayout.EndArea();}
}}