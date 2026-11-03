# Preset tests

How the presets in `presets/` and the five checked wild presets were tested for 3.1.0, with Riverheim 1.2.1.

**Biomes:** each preset rendered with the AtlasBuilder on 13 seeds (400, 1337, 2024, 1, 7, 42, 69, 123, 777, 2025, 31337, 99999, 123456). Shares are % of the land; the lowest share of any seed is shown.

**Locations:** each preset created as a new world on a dedicated server (Riverheim, Riverheim Config, Jotunn) on seeds pLDaB3MAS5, Hx7Lq2Vd9R and mT4zW8kN3e. A location check applies Valheim's own placement rules (biome, altitude, terrain flatness, distance from the centre) to every zone and counts the zones where each key location could go. Moder's altar needs 3 places, Hildir's cave 3, Hildir's camp and the Bog Witch's camp have a target of 10. "Places" below are qualifying zones, min-max over the 3 seeds.

| Preset | land % | lowest Meadows / Black Forest / Swamp / Mountain / Plains / Mistlands | Moder's altar places | Hildir's cave places | highest mountain (m) | Hildir's camp places | Bog Witch places |
|---|---|---|---|---|---|---|---|
| Stock Riverheim | 28.5 | 5.9 / 22.5 / 5.5 / 7.1 / 24.6 / 30.0 | 87-92 | 357-510 | 352-374 | 70-108 | 34-56 |
| Long Journey | 28.5 | 6.1 / 21.6 / 5.7 / 7.1 / 25.9 / 29.2 | 86-96 | 355-507 | 352-374 | 21-34 | 56-67 |
| Short Journey | 28.5 | 6.2 / 22.9 / 5.4 / 7.1 / 24.1 / 30.0 | 86-91 | 356-510 | 352-370 | 67-84 | 25-39 |
| Highlands | 28.5 | 5.8 / 20.8 / 5.8 / 11.0 / 23.7 / 28.5 | 36-63 | 114-302 | 368-754 | 27-57 | 58-71 |
| Gentle Lowlands | 28.5 | 5.9 / 23.4 / 5.6 / 5.0 / 24.9 / 30.1 | 20-43 | 14-38 | 242-275 | 41-87 | 34-47 |
| Tidy Biomes | 24.7 | 6.2 / 22.6 / 6.1 / 6.6 / 26.0 / 29.0 | 19-67 | 58-243 | 363-455 | 26-69 | 44-59 |
| Deep Forest | 27.4 | 5.2 / 41.3 / 4.9 / 7.4 / 10.8 / 26.3 | 98-102 | 355-508 | 352-374 | 91-150 | 23-38 |
| Wetlands | 27.4 | 5.5 / 20.7 / 10.7 / 7.4 / 23.3 / 27.6 | 91-94 | 354-508 | 352-374 | 35-73 | 13-28 |
| Pangaea | 39.9 | 5.9 / 22.8 / 6.0 / 8.5 / 25.4 / 28.3 | 111-248 | 195-562 | 325-402 | 124-184 | 54-74 |
| Great Rivers | 41.0 | 5.7 / 22.9 / 5.8 / 8.6 / 25.6 / 28.4 | 126-286 | 479-781 | 333-462 | 42-181 | 60-69 |
| Great Lakes | 39.9 | 5.9 / 22.4 / 5.8 / 8.3 / 26.5 / 27.7 | 146-196 | 280-769 | 359-462 | 80-200 | 50-83 |
| Inland Sea | 40.8 | 6.0 / 22.7 / 5.7 / 9.4 / 25.9 / 28.6 | 160-238 | 455-858 | 370-568 | 138-217 | 59-73 |
| Heartland | 26.1 | 12.1 / 20.6 / 6.1 / 5.8 / 24.0 / 26.1 | 12-29 | 79-130 | 382-553 | 35-114 | 44-63 |
| Archipelago | 12.9 | 11.2 / 19.8 / 5.0 / 6.8 / 22.0 / 29.8 | 27-46 | 45-150 | 290-358 | 37-96 | 15-25 |
| Horseshoe Lakes | 40.1 | 7.2 / 23.0 / 5.6 / 6.3 / 25.5 / 26.9 | 60-102 | 169-391 | 330-387 | 215-233 | 66-73 |
| Great Eye | 42.1 | 7.1 / 24.3 / 5.5 / 7.9 / 25.2 / 26.9 | 42-84 | 68-186 | 300-338 | 287-347 | 69-96 |
| Lake Ring | 39.8 | 6.8 / 22.5 / 5.0 / 9.2 / 26.3 / 27.4 | 52-70 | 600-716 | 507-794 | 120-188 | 40-62 |
| Whirlpool | 41.2 | 6.9 / 22.4 / 6.0 / 9.5 / 25.9 / 26.9 | 47-105 \* | 701-998 \* | 585-817 \* | all placed \* | all placed \* |
| Pinwheel | 42.0 | 6.6 / 24.6 / 6.2 / 6.0 / 25.8 / 28.4 | 26-36 | 79-141 | 302-331 | 147-271 | 86-101 |
| Pinwheel Rivers | 41.2 | 6.7 / 22.8 / 6.6 / 9.3 / 25.4 / 26.8 | 53-61 | 527-580 | 490-509 | 87-142 | 74-103 |
| Hurricane Lakes | 44.8 | 7.7 / 23.9 / 6.4 / 6.6 / 25.0 / 26.4 | 15-42 | 124-425 | 476-539 | 197-225 | 99-115 |
| Horseshoe Waterways | 41.2 | 6.8 / 24.0 / 6.4 / 3.9 / 25.5 / 27.3 | 6-22 | 50-153 | 379-560 | 94-132 | 53-81 |
| Atoll | 10.5 | 11.5 / 20.6 / 5.4 / 4.9 / 23.9 / 27.9 | 6-21 | 51-74 | 275-291 | 9-62 | 4-15 |
| The Alps | 28.6 | 4.0 / 16.3 / 3.5 / 28.8 / 17.1 / 20.9 | 114-133 | 438-482 | 338-358 | 88-91 | 10-21 |
| Meadow Empire | 26.5 | 34.2 / 21.3 / 2.5 / 15.8 / 17.6 / 5.5 | 26-40 | 354-441 | 537-621 | 399-474 | 0-0 |
| Biome Chaos | 28.4 | 6.2 / 21.9 / 5.6 / 7.1 / 26.3 / 29.3 | 92-98 | 355-510 | 352-370 | 46-114 | 21-37 |
\* Whirlpool is the friends' server world's exact settings; its location check ran on that server on 5 other seeds (zbhr9ELnuQ, tSU6iQ05Qy, d1To5UKnbK, XNiuyUnvNK, VJhiKdglSa), where every key location placed. It is also the only preset played in person.

What failed and why it changed is in the 3.1.0 changelog. The tools and raw logs are not in this repository.
