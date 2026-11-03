# Riverheim Config settings

Generated from `RiverheimSettings.cs` by `rhconfig-test md`; do not edit by hand. Defaults are Riverheim 1.2.1's own values.
A setting left at its default is not written, so Riverheim keeps its own value for it. Section names are the headings in
`BepInEx/config/com.valheim.riverheim.config.cfg`.

## [1. World] World (to change the world size, use World size at the bottom)

| Setting | Default | Range | What it does |
| --- | --- | --- | --- |
| `WorldRadius` (World radius (m)) | 10500 | 4000 to 100000 | Radius of the world Riverheim generates, in metres. Keep 10500 and use Expand World Size stretching for a bigger or smaller world: biome bands scale with this value, but the Ashlands and Deep North (which always begin 8000 m from the centre, where the game itself puts them), the landmass swirl and the rainfall pattern do not, so changing it distorts the layout. Values from 7800 to 9000 are refused and Riverheim's own radius is kept: there the world edge runs into the Ashlands and Deep North belts and Riverheim cannot generate the world. Below 4000 Riverheim cannot generate the world either. |
| `TileSpacing` (Tile spacing (m)) | 60 | 10 to 150 | Distance between generation points in metres. Lower values add detail but take much longer (10: about 30 times longer), and river and lake counts grow with the number of points. Any change gives a different world for the same seed. Above 150 Riverheim can fail to generate the world. |
| `SeaFloorDepth` (Sea floor depth) | -40 | -1000 to 0 | Height the sea floor settles to at the world edge and in the polar trenches, also used as the floor when shaping terrain. More negative values mean deeper edges and trenches. Above 0 Riverheim cannot generate the world. |
| `OceanBiomeDepth` (Ocean biome depth) | -20 | -1000 to 1000 | Water must be deeper than this, and far enough from the coast, to count as the Ocean biome. More negative values mean fewer waters count as Ocean. |
| `MountainHeight` (Mountain height) | 50 | 0 to 200 | Height Riverheim treats as mountain level when shaping terrain and scoring which high ground becomes the Mountain biome. Lower values make more mountains. Below 0 or above about 200 Riverheim cannot generate the world. |
| `StartingAreaRadius` (Starting area (m)) | 870 | 0 to 10000 | Size of the gentle area around spawn in metres, where hills are shaped like flatland. Larger values make a bigger gentle start; below about 400 there is no gentle area, the same as 0. |

## [2. Rivers] Rivers

| Setting | Default | Range | What it does |
| --- | --- | --- | --- |
| `OriginDensity` (River origin density) | 0.25 | 0 to 1 | Share of suitable coastline tiles that become river mouths. Higher values make more rivers, up to about 0.5, where every suitable spot is used; 0 turns rivers off. |
| `MinLandNeighbors` (Min land neighbours) | 2 | 0 to 8, whole number | Land tiles a coastline tile needs next to it to start a river. Higher values keep river mouths off thin peninsulas and small islands. |
| `WidthScale` (Width scale) | 140 | 0 to 10000 | River width = WidthScale x flow ^ WidthPower + WidthOffset, never below zero. Scales every river's width. |
| `WidthPower` (Width power) | 0.4 | 0 to 10 | How strongly river width grows with water flow. Higher values make big rivers much wider than small streams. |
| `WidthOffset` (Width offset) | -6 | -1000 to 1000 | Added to every river width. Negative values thin out small streams. |
| `MinStrahler` (Min Strahler order) | 2 | 1 to 20, whole number | River branches below this Strahler order are removed. Higher values keep only the bigger branches; with the default Min river width, 1 removes nothing more than 2 does. |
| `MinWidth` (Min river width (m)) | 14.5 | 3 to 1000 | River segments narrower than this are removed. Higher values drop thin streams. The lowest allowed value is 3: at 1 Riverheim fails to generate the world, and at 0 it keeps every trickle and runs out of memory. |
| `MaxWidthDifference` (Max tributary ratio) | 2.2 | 0 to 1000 | Where rivers join, a side branch is removed if the widest incoming branch is more than this many times wider. Higher values keep more small tributaries; from about 5 up they are all kept, the same as 0. |
| `MeanderPeriod` (Meander period) | 3.4 | 0.5 to 100 | Length of river bends, measured in river widths, so wider rivers get bigger loops. Higher values make longer, gentler bends; 0 crashes Riverheim, so the minimum is 0.5. |
| `MeanderAmplitude` (Meander amplitude) | 1.35 | 0 to 100 | Strength of river bends. Higher values make rivers wind more. |

## [3. Lakes] Lakes

| Setting | Default | Range | What it does |
| --- | --- | --- | --- |
| `Budget` (Lake budget) | 0.0055 | 0 to 1 | Share of generation points picked as lake starting points, which then grow into lakes. Higher values make more lake area. |
| `NoiseScale` (Lake noise scale) | 600 | 1 to 100000 | Size of the random pattern that decides where lakes prefer to form. Larger values group lakes into bigger regions. |
| `LowlandContribution` (Lowland pull) | 0.35 | -100 to 100 | How strongly lakes prefer flat lowland. Above about 1 it makes no further difference; negative values push lakes away from lowland. |
| `CuriosityContribution` (Terrain interest pull) | 0.8 | -100 to 100 | How strongly lakes prefer notable spots along river systems. |
| `LakeSize` (Lake size (m)) | 50 | 0 to 300 | How far lakes grow out from their starting points, in metres (varied by Lake size variability). Lower values leave fewer, smaller lakes; at 300 neighbouring lakes join into large inland waters. Much higher values flood most of the inland (1000), so the maximum is 300. |
| `LakeSizeVariability` (Lake size variability) | 0.7 | 0 to 3 | How much Lake size varies from place to place, which changes lake shapes and how evenly sized they are. 0 grows every lake by the same distance. |
| `LakeMinCoastDistance` (Lake distance from sea (m)) | 200 | 0 to 2000 | Lakes only form on land at least this far from the sea, in metres. 0 also allows lakes near the coast; higher values push lakes inland, where they can gather into a few large lakes (seed 400 at 1500). |

## [4. Biomes] Biome placement bias

| Setting | Default | Range | What it does |
| --- | --- | --- | --- |
| `MeadowsBias` (Meadows bias) | 0 | -1000 to 1000 | Flat bonus to the Meadows score wherever biomes compete for land. Higher values let it win more land. |
| `ForestBias` (Black Forest bias) | -10 | -1000 to 1000 | Flat bonus to the Black Forest score wherever biomes compete for land. Higher values let it win more land. |
| `SwampBias` (Swamp bias) | 8 | -1000 to 1000 | Flat bonus to the Swamp score wherever biomes compete for land. Higher values let it win more land. |
| `PlainsBias` (Plains bias) | 5 | -1000 to 1000 | Flat bonus to the Plains score wherever biomes compete for land. Higher values let it win more land. |
| `MistlandsBias` (Mistlands bias) | 0 | -1000 to 1000 | Flat bonus to the Mistlands score wherever biomes compete for land. Higher values let it win more land. |

## [5. Biome Amounts] Biome amounts (share of contested land)

| Setting | Default | Range | What it does |
| --- | --- | --- | --- |
| `MeadowsWeight` (Meadows amount) | 69.5 | 0 to 100000 | How much of the contested land Meadows takes. Biomes claim land in proportion to these amounts, so raising one gives that biome more land within its bands. |
| `ForestWeight` (Black Forest amount) | 258.5 | 0 to 100000 | How much of the contested land Black Forest takes. Biomes claim land in proportion to these amounts, so raising one gives that biome more land within its bands. Riverheim 1.1.1 moved 2.5 of this to the lowland Black Forest variant. |
| `SwampWeight` (Swamp amount) | 76 | 0 to 100000 | How much of the contested land Swamp takes. Biomes claim land in proportion to these amounts, so raising one gives that biome more land within its bands. |
| `PlainsWeight` (Plains amount) | 283 | 0 to 100000 | How much of the contested land Plains takes. Biomes claim land in proportion to these amounts, so raising one gives that biome more land within its bands. |
| `MistlandsWeight` (Mistlands amount) | 305 | 0 to 100000 | How much of the contested land Mistlands takes. Biomes claim land in proportion to these amounts, so raising one gives that biome more land within its bands. |
| `MarshWeight` (Marsh amount) | 5.5 | 0 to 100000 | How much of the contested land Marsh takes. Marsh is the rare, mostly submerged sub-biome of Meadows found next to water; the game treats it as Meadows. Raising this makes more marsh patches. |
| `ForestLowlandsWeight` (Lowland Black Forest amount) | 2.5 | 0 to 100000 | How much of the contested land the lowland Black Forest variant takes. It only appears near spawn and prefers low ground close to water, to put tin within early reach. 0 turns it off. |

## [6. Biome Bands] Biome bands (% of the way from spawn to the world edge)

| Setting | Default | Range | What it does |
| --- | --- | --- | --- |
| `MeadowsFadeEnd` (Meadows fades by (%)) | 50 | 1 to 150 | Meadows becomes less likely the further you travel from spawn and reaches its full penalty at this percentage of the world radius. Lower values keep Meadows closer to spawn. |
| `SwampStart` (Swamp starts (%)) | 20 | 3 to 150 | Swamp can appear from this percentage of the way from spawn to the world edge (travel distance), fading in over the 2% before it. |
| `SwampEnd` (Swamp ends (%)) | 58 | 3 to 150 | Swamp stops appearing past this percentage of the way from spawn to the world edge, fading out over the next 2%. |
| `PlainsStart` (Plains starts (%)) | 29 | 3 to 150 | Plains can appear from this percentage of the way from spawn to the world edge (travel distance), fading in over the 2% before it. |
| `PlainsEnd` (Plains ends (%)) | 66 | 3 to 150 | Plains stops appearing past this percentage of the way from spawn to the world edge, fading out over the next 2%. |
| `MistlandsStart` (Mistlands starts (%)) | 60 | 6 to 150 | Mistlands can appear from this percentage of the way from spawn to the world edge (travel distance) onwards, fading in over the 5% before it. |

## [7. Landmass] Landmass

| Setting | Default | Range | What it does |
| --- | --- | --- | --- |
| `LandCohesion` (Land cohesion) | 0.4 | 0 to 100 | How strongly new land sticks to land already painted. Higher values gather the land into fewer, larger continents; lower values scatter it into more islands. AtlasBuilder's single-landmass Token preset uses 20. |
| `LandDistanceWeighting` (Land distance weighting) | 0.5 | 0 to 100 | How much distance from already painted land counts when Riverheim decides where to paint more. Higher values keep landmasses more compact. |
| `SwirlRays` (Swirl arms) | 8 | 0 to 32, whole number | Number of arms in the spiral pattern that keeps landmasses apart and gives Riverheim worlds their swirl. 0 turns the swirl off (AtlasBuilder's Mini preset does this). |
| `SwirlExponent` (Swirl twist) | 1.4 | 0 to 10 | How quickly the swirl arms wind round as they go outwards. Higher values twist the arms more; 1 or less turns the swirl off, leaving land in large round masses. |
| `SwirlStartRadius` (Swirl start radius (m)) | 5800 | 0 to 100000 | Distance from the centre, in metres, where the swirl arms begin to shape the land. Smaller values bring the swirl closer to spawn; beyond the world radius there is no swirl at all. |
| `HarborRadius` (Harbor radius (m)) | 1700 | 0 to 100000 | Size of the sheltered water area Riverheim keeps near the centre of the world, in metres. 0 removes it (AtlasBuilder's Mini preset does this). |
| `HarborCircularity` (Harbor circularity) | 0.045 | 0 to 10 | How round the central harbor area is kept. Higher values make it rounder; 0 removes the harbor, like Harbor radius 0. |
| `SmallIslandSizeThreshold` (Remove islands below (m)) | 0 | 0 to 4000 | Landmasses smaller than about this many metres across are removed after painting. 0 keeps every island; Riverheim's own Deep North region uses 220 to clear small ones. Above about 4000 it can remove every landmass and Riverheim fails. |
| `CoastalTrimDistance` (Coastal trim distance (m)) | 85 | 0 to 1000 | How far the coastline is trimmed back from the painted land edge, in metres. Higher values make landmasses a bit smaller with more irregular coasts; near 0 the land joins into large continents. Above about 1000 so much land is trimmed that Riverheim fails. |
| `IslandMergeThreshold` (Island merge threshold) | 0.25 | 0 to 10 | How readily neighbouring land partitions merge into one landmass. Lower values merge more. |
| `CoastalTrimVariance` (Coastal trim variance) | 0.32 | 0 to 2 | How much Coastal trim distance varies along the coast. Higher values make more ragged coasts and break off more small islands; 0 trims evenly. Any change reshapes the land across the whole world for the same seed. |
| `SwirlWarp` (Swirl warp) | 0.35 | 0 to 2 | How strongly noise distorts the edges of the swirl arms, the central harbor and the outer ocean. 0 gives smooth swirl arms; higher values break the land into more, smaller islands. Any change reshapes the land across the whole world for the same seed. |

## [8. Mountains] Mountains

| Setting | Default | Range | What it does |
| --- | --- | --- | --- |
| `MountainScoreThreshold` (Mountain biome threshold) | 0.85 | 0 to 10 | How well high ground must score as mountain terrain before it becomes the Mountain biome. Lower values turn more high ground into Mountain; above 1 nothing qualifies and the world has no Mountain biome. |
| `MountainCutdownRatio` (Mountain cut-down ratio) | 0.88 | 0 to 1 | Share of height taken off the mountain candidates Riverheim does not keep as mountains when it settles the terrain. Higher values flatten rejected mountains more; values up to about 0.5 look the same as 0, which leaves them standing. |
| `MountainMinPatchSize` (Mountain min patch size) | 180 | 0 to 100000 | Mountain patches smaller than this are culled after settling. Higher values leave only the big ranges. |
| `MountainSelectionRandomness` (Mountain selection randomness) | 4 | 0 to 1000 | Randomness in which mountain candidates are chosen. 0 always picks the best-scoring ones; higher values pick more freely. |
| `MountainAreaScore` (Mountain area score) | 0.02 | -10 to 10 | How much a mountain candidate's area counts in its score. Higher values favour bigger mountain regions. |
| `MountainEdgeTrim` (Mountain edge trim) | 20 | 0 to 1000 | How far mountain edges are trimmed back, in metres. Higher values make mountains smaller and steeper-sided. |
| `MountainPeakRate` (Mountain peak rate) | 0.4 | 0 to 1 | Share of suitable mountain tops that get a peak feature: a rock spire or a raised, rounded peak. Higher values add more; 0 removes them. |
| `MountainSpireMinHeight` (Mountain spire min height (m)) | 32 | 0 to 200 | Lowest height of the rock spires on mountain peaks, in metres above the ground they stand on. Each spire gets a random height between this and the max height. |
| `MountainSpireMaxHeight` (Mountain spire max height (m)) | 45 | 0 to 200 | Highest height of the rock spires on mountain peaks, in metres above the ground they stand on. At 200 they show on the map as tall terraced cones. |

## [9. River Features] River features

| Setting | Default | Range | What it does |
| --- | --- | --- | --- |
| `ChannelWidth` (Channel width (m)) | 40 | 0 to 500 | Width of channels, the straits Riverheim cuts through large landmasses to connect distant waters. 0 turns channels off. Wide channels need far more memory to generate (500: about 2 GB, 1500: about 15 GB), so the maximum is 500. |
| `ChannelMeanderAmplitude` (Channel meander amplitude) | 0.75 | 0 to 100 | Strength of bends in channels, like Meander amplitude for rivers. |
| `RainfallScale` (Rainfall pattern size (m)) | 1050 | 1 to 100000 | Size of the rainfall pattern that feeds rivers, in metres. Larger values make bigger wet and dry regions. |
| `RainfallVariability` (Rainfall variability) | 1.9 | 0 to 100 | Contrast between wet and dry regions. Higher values make river sizes vary more across the world. |
| `RainfallMinimum` (Rainfall minimum) | 0.05 | 0.001 to 10 | Lowest rainfall any tile gets. Higher values give dry regions more water, so more small rivers survive. Must stay above 0: at exactly 0 Riverheim fails to generate the world. |
| `RainfallBasinContribution` (Basin contribution) | 0.7 | 0 to 10 | How much a river's drainage basin adds to its flow. Higher values make long rivers bigger. |
| `SourceCuriosity` (River source features) | 0.1 | 0 to 100 | How notable river sources are. Notable spots attract lakes (Terrain interest pull) and local terrain features such as crags and ponds. |
| `ConfluenceCuriosity` (River confluence features) | 1 | 0 to 100 | How notable places where rivers run close together are. Notable spots attract lakes and local terrain features. |
| `BendCuriosity` (River bend features) | 1 | 0 to 100 | How notable sharp river bends are. Notable spots attract lakes and local terrain features. |
| `SourcePondChance` (River source ponds) | 0.6 | 0 to 1 | Chance that the source of a long enough river gets a small pond, roughly 20 to 30 m across. 0 removes them. The ponds are small: on a 4096 px map they only show in close-ups. |

## [10. Sub-biomes] Sub-biomes

| Setting | Default | Range | What it does |
| --- | --- | --- | --- |
| `MistgladeRate` (Mistglade rate) | 0.03 | 0 to 1 | Share of Mistlands turned into Mistglade, the rare mist-free sub-biome with mellow terrain. 0 turns Mistglade off. |
| `MistgladePatchSize` (Mistglade patch size) | 117 | 0 to 100000 | Size Mistglade patches aim for, in generation tiles. Larger values make fewer, bigger glades. |
| `MarshBaseHeight` (Marsh base height) | -0.25 | -50 to 50 | Height marsh ground is pulled towards, relative to sea level. Lower values put more of the marsh under water. |
| `SwampBaseHeight` (Swamp base height) | -0.25 | -50 to 50 | Height swamp ground is pulled towards, relative to sea level. Lower values put more of the swamp under water. |
| `ForestLowlandsShapingOffset` (Lowland forest shaping offset) | 2 | -100 to 100 | Height offset used when shaping the lowland Black Forest variant's terrain. |
| `ForestLowlandsShapingIntensity` (Lowland forest shaping intensity) | 1.25 | 0 to 100 | How strongly the lowland Black Forest variant's terrain is reshaped. Higher values make it stand out more from normal Black Forest. |

## [11. Terrain] Terrain feel

| Setting | Default | Range | What it does |
| --- | --- | --- | --- |
| `CliffIntensity` (Cliff intensity) | 5 | 0 to 100 | How strongly steep slopes are sharpened into cliffs. Higher values make cliffs taller and more frequent; 0 leaves slopes smooth. |
| `CliffTerraceHeight` (Cliff terrace height) | 30 | 0 to 1000 | Height between the terraces that cliffs are broken into. |
| `TerracingStep` (Terracing step) | 2 | 0 to 100 | Height step of the gentle terracing applied to terrain. Larger values make more pronounced steps; 0 removes them. |
| `FlatlandThreshold` (Flatland amount) | 0.275 | 0 to 1 | Threshold of the noise pattern that marks land as flat lowland. Higher values make more flatland; lower values make more rolling terrain. Above about 0.35 the flatland erases mountain ground: at 0.4 the Mountain biome (and its silver) is almost gone. |
| `LandSlope` (Land slope) | 1.06 | 0.2 to 100 | Overall steepness of land rising away from water. Higher values make higher, steeper terrain inland. Below 0.2 Riverheim can fail on some seeds. |
| `ErosionRate` (Erosion rate) | 0.12 | 0 to 10 | Strength of the water erosion pass that settles the terrain. Higher values wear terrain down and smooth it more. |
| `MeadowsShapingIntensity` (Meadows shaping intensity) | 0.75 | 0 to 100 | How strongly Meadows terrain is reshaped after biome placement. Higher values make Meadows terrain more distinct from its surroundings. |
| `PlainsShapingIntensity` (Plains shaping intensity) | 0.5 | 0 to 6 | How strongly Plains terrain is reshaped after biome placement. Higher values make Plains terrain more distinct from its surroundings. Above 6 Riverheim cannot generate the world. |
| `HillRate` (Hill rate) | 0.6 | 0 to 1 | Share of suitable spots in Meadows, Black Forest and Plains that get a small rounded hill. Higher values add more; 0 removes them. |
| `ShorePlateauRate` (Shore plateau rate) | 0.45 | 0 to 1 | Share of suitable spots on land next to water (from Shore plateau min height up to 48 m high) that get a raised plateau with a steep side. Higher values add more; 0 removes them. |
| `ShorePlateauMinHeight` (Shore plateau min height (m)) | 19 | 0 to 100 | Land next to water must be at least this high, in metres, to get a shore plateau (see Shore plateau rate). Lower values allow them on lower ground, so there are more; from 48 up there are none. |
| `RiverBankMaxHeight` (River bank max height) | 80 | 0 to 200 | Height up to which river banks are carved into the terrain. Lower values carve rivers less deeply; at 0 most rivers are gone from the map. Higher values change little but need much more memory to generate (500: about 4 times as much as the default), so the maximum is 200. |
| `RiverBankSmoothness` (River bank smoothness) | 3 | 0.5 to 30 | How softly river banks blend into the surrounding land. Higher values make wider, flatter river valleys; at 30 rivers become broad, flooded valleys. At 0 Riverheim cannot generate the world, so the minimum is 0.5. |
| `MistlandsRoughness` (Mistlands roughness) | 130 | 0 to 400 | Height of the Mistlands' jagged hills and gullies. Lower values make smoother Mistlands, and at 0 their edges sink into shallow water; higher values make them rougher and higher. |
| `SwampPathDepth` (Swamp path depth) | -14.75 | -40 to 20 | Height of the winding raised paths through swamps. Higher values lift the paths and the swamp ground with them: at 20 the swamp is almost dry. Lower values put more of it under water. |

## [12. Biome Patches] Biome patch sizes

| Setting | Default | Range | What it does |
| --- | --- | --- | --- |
| `MeadowsPatchSize` (Meadows patch size) | 200 | 50 to 1000 | Size Meadows patches aim for while biomes compete for land. Lower values split Meadows into many small patches and give it more land overall (50: about 70% more land in about 12 times as many patches, seeds 400 and 1337); higher values make fewer, larger patches. |
| `ForestPatchSize` (Black Forest patch size) | 230 | 50 to 1000 | Size Black Forest patches aim for while biomes compete for land. Lower values split Black Forest into many small patches and give it more land overall (50: about 18% more land in about 4 times as many patches, seeds 400 and 1337); higher values make fewer, larger patches. |
| `SwampPatchSize` (Swamp patch size) | 570 | 100 to 3000 | Size Swamp patches aim for while biomes compete for land. Lower values split Swamp into many small patches and give it more land overall (100: about 70% more land in about 10 times as many patches, seeds 400 and 1337); higher values make fewer, larger swamps. |
| `PlainsPatchSize` (Plains patch size) | 650 | 100 to 3000 | Size Plains patches aim for while biomes compete for land. Lower values split Plains into many small patches and give it more land overall (100: about 11% more land in about 3 times as many patches, seeds 400 and 1337); higher values make fewer, larger patches. |
| `MistlandsPatchSize` (Mistlands patch size) | 210 | 50 to 1000 | Size Mistlands patches aim for while biomes compete for land. Lower values split Mistlands into many small patches and give it more land overall (50: about 10% more land in about twice as many patches, seeds 400 and 1337); higher values make fewer, larger patches. |
| `MarshPatchSize` (Marsh patch size) | 65 | 10 to 500 | Size Marsh patches aim for while biomes compete for land. Lower values make many small marsh patches; higher values make fewer, larger ones. |

## [13. Forests] Forests

| Setting | Default | Range | What it does |
| --- | --- | --- | --- |
| `ForestPatternSize` (Forest pattern size (m)) | 250 | 50 to 2000 | Size, in metres, of the random pattern that sets how densely land is wooded. AtlasBuilder maps show it only as small changes in the dark forest patches near water. |
| `MeadowsRiversideTrees` (Meadows riverside trees) | -0.14 | -1 to 1 | Added to how densely Meadows is wooded within 50 m of a river, fading out with distance. Negative values keep Meadows riverbanks open; positive values put forest along them. |
