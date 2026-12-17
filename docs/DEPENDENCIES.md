# Mapa integracji

Analiza tekstowa po migracji. Kolumny pokazują nazwy plików występujące w kodzie i wybrane wywołania. Nazwy występujące w komentarzach, komunikatach i testach także mogą dać dopasowanie. Klasy pomocnicze o innych nazwach oraz połączenia przez Inspektor wymagają osobnego sprawdzenia.

| Skrypt | Odwołania | Obszary kontroli |
|---|---|---|
| AlchemySession | CultivationContent, CultivationInventory |    |
| AmbientQiField | — |    |
| AncientGodBody | CultivationContent, CultivationInventory, SpiritualDevelopment |    |
| AncientRestrictionSite | CultivationRealm, FormationBlueprint, PlacedFormation | PlayerPrefs   |
| ArtifactPowers | CultivationContent, CultivationInventory, CultivationProgression, DomainCombatBody, QiResource, SpiritualDevelopment |    |
| BeastHarvest | CultivationInventory, DomainCombatBody, SpiritBeast |    |
| CharacterIdentity | — | PlayerPrefs   |
| CombatTechniqueExecutor | CultivationContent, CultivationInjury, CultivationPower, DomainCombatBody, QiProjectile, TechniqueAndArtifactUser |    |
| CultivationContent | CultivationInjury, CultivationRealm |    |
| CultivationInjury | CultivationProgression, MajorBreakthroughTrial, MeditationController, MeditationWard, QiResource, SeaOfMemories | PlayerPrefs  wyszukiwanie globalne |
| CultivationInventory | CultivationContent, CultivationInjury, CultivationProgression, CultivationRealm, QiResource, SpatialPouch |    |
| CultivationPower | CultivationProgression |    |
| CultivationProgression | CultivationInjury, CultivationRealm |    |
| CultivationRealm | — |    |
| CultivatorCompanions | CultivationProgression, QiResource |    |
| CultivatorEnemyAI | DomainCombatBody, PlacedFormation, SwordCombat |    |
| CultivatorLifeAI | AmbientQiField, CultivationInventory, CultivationProgression, CultivatorEnemyAI, DomainCombatBody, PlacedFormation, QiResource, SectCommunity, WorldCultivationProfile |    |
| CultivatorLifespan | CultivationProgression, WorldCultivationClock | PlayerPrefs   |
| DaoConfrontation | DomainCatalog, DomainInsight, PersonalDao |    |
| DaoInterpretationEffects | DomainCatalog, DomainCombat |    |
| DaoPractice | GameInput, CultivationProgression, CultivationRealm, DomainCatalog, DomainInsight, PersonalDao | PlayerPrefs wejście  |
| DispersedDivineSense | CultivationProgression, PersonalDao, QiResource, SettlementHistory, SpiritualDevelopment |    |
| DivineSenseView | GameInput, AmbientQiField, CultivationProgression, PlacedFormation, QiConcealment, QiRealmVisual, SeaOfMemories, SpiritualDevelopment |  wejście wyszukiwanie globalne |
| DomainCatalog | CultivationContent, CultivationRealm |    |
| DomainClash | CultivationInjury, CultivationPower, DaoConfrontation, DomainCombatBody, DomainManifestation, DomainWorldVisual, SeaOfMemories |    |
| DomainCombat | GameInput, DaoInterpretationEffects, DomainClash, DomainInsight, DomainManifestation, DomainVisualProfile, DomainWorldVisual, PersonalDao, SeaOfMemories |  wejście  |
| DomainCombatBody | CultivationInjury, CultivationInventory, DaoInterpretationEffects, PlacedFormation |    |
| DomainInsight | CultivationContent, CultivationProgression, CultivationRealm, DomainCatalog, SeaOfMemories |    |
| DomainManifestation | CultivationContent, CultivationProgression, CultivationRealm, DomainClash, DomainCombatBody, DomainInsight, QiResource |    |
| DomainVisualProfile | — |    |
| DomainWorldVisual | DaoConfrontation, DomainClash, DomainManifestation |    |
| FormationBlueprint | CultivationContent, CultivationRealm |    |
| FoundationTrial | GameInput, CultivationProgression, CultivationRealm, MeditationController |  wejście  |
| GameInput | — |    |
| MajorBreakthroughTrial | GameInput, CultivationContent, CultivationInjury, CultivationInventory, CultivationProgression, CultivationRealm, DomainInsight, MeditationController, NascentSoulProfile, SeaOfMemories |  wejście  |
| MeditationController | GameInput, AmbientQiField, CultivationInjury, CultivationInventory, CultivationProgression, CultivationRealm, MajorBreakthroughTrial, MeditationSite, PlacedFormation, QiResource, SeaOfMemories, ThirdPersonMotor |  wejście  |
| MeditationInteractor | GameInput, MeditationController, MeditationSite |  wejście  |
| MeditationSite | AmbientQiField |    |
| MeditationWard | — |    |
| MemoryEnlightenment | — |    |
| MemoryRecorder | MemoryReplayActor, SeaOfMemories |   wyszukiwanie globalne |
| MemoryReplayActor | — |    |
| MemoryReplayDefinition | — |    |
| NascentSoulProfile | DomainCatalog | PlayerPrefs   |
| PersonalDao | CultivationProgression, DomainCatalog, DomainInsight, MeditationController, SeaOfMemories |    |
| PlacedFormation | AmbientQiField, CultivationContent, CultivationInjury, CultivationInventory, CultivationProgression, CultivationRealm, DomainCombatBody, FormationBlueprint, QiResource, RestrictionAnalysis, RestrictionArchive, RestrictionKnowledge, RestrictionMastery, RestrictionVisual, SpiritualDevelopment, WorldCultivationClock |    |
| ProtectedCultivationZone | — |   wyszukiwanie globalne |
| QiConcealment | GameInput, CultivationProgression, CultivationRealm, SeaOfMemories | PlayerPrefs wejście  |
| QiMeditationView | GameInput, MajorBreakthroughTrial, MeditationController, SeaOfMemories |  wejście  |
| QiProjectile | CultivationPower, DomainCombatBody |    |
| QiRealmVisual | — |    |
| QiResource | — |    |
| RecordedMemoryPlayer | MemoryRecorder |    |
| RenegadeSmokeTests | AlchemySession, AmbientQiField, CultivationContent, CultivationInjury, CultivationInventory, CultivationPower, CultivationProgression, CultivationRealm, CultivatorLifespan, DomainCatalog, DomainClash, DomainCombat, DomainCombatBody, DomainInsight, DomainManifestation, FormationBlueprint, MeditationController, MeditationSite, PlacedFormation, QiConcealment, QiRealmVisual, QiResource, RestrictionMastery, SectCommunity, SpatialPouch, TechniqueAndArtifactUser, WorldCultivationProfile |    |
| RestrictionAnalysis | GameInput, CultivationInventory, PlacedFormation, RestrictionArchive, RestrictionKnowledge, RestrictionMastery |  wejście  |
| RestrictionArchive | CultivationInventory, FormationBlueprint, PlacedFormation, WorldCultivationClock | PlayerPrefs   |
| RestrictionKnowledge | CultivationInventory, FormationBlueprint, PlacedFormation, RestrictionAnalysis | PlayerPrefs   |
| RestrictionMastery | CultivationContent, CultivationInventory | PlayerPrefs   |
| RestrictionVisual | CultivationInventory, DivineSenseView, PlacedFormation |    |
| SeaOfMemories | GameInput, CultivationInjury, CultivationProgression, CultivationRealm, DaoPractice, DomainCatalog, DomainInsight, MeditationController, MemoryEnlightenment, MemoryRecorder, MemoryReplayDefinition, PersonalDao, QiResource, RecordedMemoryPlayer | PlayerPrefs wejście  |
| SeclusionSession | CultivationProgression, CultivatorLifespan, MajorBreakthroughTrial, MeditationController, SeaOfMemories, WorldCultivationClock |    |
| SeclusionThreat | CultivationInventory, CultivationProgression, CultivatorEnemyAI, MeditationController, PlacedFormation, ProtectedCultivationZone, SpatialPouchRaider |    |
| SectCommunity | CultivationContent, CultivationInventory, CultivationProgression, CultivationRealm, WorldCultivationProfile |    |
| SettlementHistory | CultivationProgression, DivineSenseView, PersonalDao, SpiritualDevelopment, WorldCultivationClock |    |
| SignificantDaoEvent | PersonalDao |    |
| SpatialPouch | CultivationInventory, DomainCombatBody, QiResource, RestrictionMastery |    |
| SpatialPouchRaider | CultivationInventory, CultivatorEnemyAI, DomainCombatBody, SpatialPouch |    |
| SpiritBeast | CultivationContent, CultivationInventory, CultivationProgression, DomainCombatBody |    |
| SpiritualAttack | CultivationInjury, CultivationPower, CultivationProgression, DomainCombatBody, QiResource, SpiritualDevelopment |    |
| SpiritualDevelopment | CultivationContent, CultivationInjury, CultivationInventory, CultivationProgression, TechniqueAndArtifactUser |    |
| StoryQuestJournal | CultivationContent, CultivationInventory, PersonalDao, SignificantDaoEvent | PlayerPrefs   |
| SwordCombat | GameInput, CultivationPower, DomainCombatBody, MeditationController |  wejście  |
| SwordFlight | GameInput, CultivationProgression, DomainCombatBody, MeditationController, QiResource, ThirdPersonMotor |  wejście  |
| TechniqueAndArtifactUser | CultivationContent, CultivationInjury, CultivationInventory, CultivationProgression, DomainCombatBody, QiResource |    |
| ThirdPersonMotor | GameInput, DomainCombatBody |  wejście  |
| WorldCultivationClock | — | PlayerPrefs   |
| WorldCultivationProfile | — |    |
| WorldHistorySimulation | WorldCultivationClock | PlayerPrefs   |
