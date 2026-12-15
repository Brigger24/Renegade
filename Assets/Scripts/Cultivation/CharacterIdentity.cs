using UnityEngine;
namespace Renegade.Cultivation {
public sealed class CharacterIdentity:MonoBehaviour {
[SerializeField] private string persistentId="player";
[SerializeField] private Renderer[] outfits;
[SerializeField] private bool showCreator;
[System.Serializable] public class Profile{public string name="Cultivator";public int outfit;public float height=1;}
public Profile Data=new Profile();
private Vector3 baseScale;
private void Awake(){baseScale=transform.localScale;try{Data=JsonUtility.FromJson<Profile>(PlayerPrefs.GetString("Renegade.Identity."+persistentId,""))??new Profile();}catch{}Apply();}
public void Apply(){Data.height=Mathf.Clamp(Data.height,.85f,1.15f);transform.localScale=baseScale*Data.height;for(int i=0;i<outfits.Length;i++)if(outfits[i]!=null)outfits[i].enabled=i==Data.outfit;}
private void OnGUI(){if(!showCreator)return;GUILayout.BeginArea(new Rect(20,20,280,230),GUI.skin.box);Data.name=GUILayout.TextField(Data.name,40);Data.height=GUILayout.HorizontalSlider(Data.height,.85f,1.15f);if(outfits.Length>0&&GUILayout.Button("Next outfit"))Data.outfit=(Data.outfit+1)%outfits.Length;Apply();if(GUILayout.Button("Confirm")){PlayerPrefs.SetString("Renegade.Identity."+persistentId,JsonUtility.ToJson(Data));PlayerPrefs.Save();showCreator=false;}GUILayout.EndArea();}
}}