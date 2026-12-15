using UnityEngine;
namespace Renegade.Cultivation {
public sealed class SignificantDaoEvent:MonoBehaviour {
[SerializeField] private string stableMilestoneId;
[SerializeField] private string experienceTag;
[SerializeField,Range(.12f,.2f)] private float significance=.15f;
// Invoke only from a completed quest, encounter or other authoritative gameplay outcome.
// The ID identifies the authored milestone, never an instance, spawn or random GUID.
public bool Complete(PersonalDao player){
if(player==null||string.IsNullOrWhiteSpace(stableMilestoneId)||string.IsNullOrWhiteSpace(experienceTag))return false;
string id="milestone:"+stableMilestoneId.Trim();
return player.WitnessSignificant(id,experienceTag,significance,id);
}
}}
