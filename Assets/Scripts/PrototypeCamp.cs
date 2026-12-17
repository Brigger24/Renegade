using UnityEngine;
using UnityEngine.InputSystem;
using Renegade.Cultivation;

namespace Renegade
{
    public sealed class PrototypeCamp : MonoBehaviour
    {
        public MeditationSite site;
        public Transform seal, sword;
        public DomainCombatBody dummy;
        public FormationBlueprint ward, restriction;
        public ParticleSystem flow;

        CultivationInventory bag;
        DomainCombatBody body;
        CultivationProgression progress;
        MeditationController meditation;
        QiResource qi;
        SwordCombat combat;
        Quaternion rest;
        float swing;
        bool inventory;
        PlacedFormation shield;

        void Start()
        {
            bag = GetComponent<CultivationInventory>();
            body = GetComponent<DomainCombatBody>();
            progress = GetComponent<CultivationProgression>();
            meditation = GetComponent<MeditationController>();
            qi = GetComponent<QiResource>();
            combat = GetComponent<SwordCombat>();
            rest = sword.localRotation;
            combat.Attacked += Swing;
            bag.Add(ward.manual);
            bag.Learn(ward.manual);
            bag.Add(ward.fuel, 6);
            foreach (var cost in ward.materials) bag.Add(cost.item, cost.quantity);
            shield = PlacedFormation.Build(bag, ward, site.transform.position);
            PlacedFormation.Ancient(restriction, seal.position, 1, 1, 2);
        }

        void Swing() => swing = .38f;

        void Update()
        {
            if (Keyboard.current?.iKey.wasPressedThisFrame == true) inventory = !inventory;
            if (GameInput.GetKeyDown(KeyCode.F) && NearSite() && !meditation.IsMeditating)
                meditation.BeginMeditation(site);
            if (meditation.IsMeditating && !flow.isPlaying) flow.Play();
            if (!meditation.IsMeditating && flow.isPlaying) flow.Stop();
            if (swing > 0)
            {
                swing = Mathf.Max(0, swing - Time.deltaTime);
                sword.localRotation = Quaternion.Euler(85 * Mathf.Sin(Mathf.PI * swing / .38f), 0, 0) * rest;
            }
        }

        bool NearSite() => (site.transform.position - transform.position).sqrMagnitude < 10;

        void OnGUI()
        {
            GUI.Box(new Rect(12, 12, 390, 82), "Dolina • " + progress.CultivationLabel);
            GUI.Label(new Rect(25, 36, 370, 24), $"HP {body.Health:0}     Qi {qi.CurrentQi:0}/{qi.MaximumQi:0}     Tarcza {shield?.Remaining:0}     Cel {dummy.Health:0}");
            GUI.Label(new Rect(25, 60, 370, 25), meditation.IsMeditating ? "Przeciągnij Qi do środka • Esc kończy" :
                NearSite() ? "F • Medytuj" : "F przy platformie • R przy steli • I ekwipunek");
            if (inventory)
                GUI.Box(new Rect(Screen.width - 255, 12, 240, 98),
                    $"Ekwipunek\nJian • w dłoni\nKamienie duchowe × {bag.Count(ward.fuel)}\nPodręcznik × {bag.Count(ward.manual)}");
        }
    }
}
