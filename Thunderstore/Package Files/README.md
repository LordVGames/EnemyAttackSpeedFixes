# EnemyAttackSpeedFixes

This fixes a few enemy attacks not scaling with attack speed:
- Stone golem's clap attack
- Stone titan fist attack
- Stone titan orb
- - Fire rate
- - Rise speed (the titan animation is scaled but not the orb's speed)
- Stone titan laser tick rate
- All of the stone titan fixes also apply to Aurelionite
- Mithrix's hammer slam

Weirdly enough in vanilla the sound for some of these attacks still scale with attack speed even though the attack itself doesn't, so some of these attacks not actually scaling with attack speed probably wasn't intentional.

This mod also has a few related changes that aren't really *fixes* as much as they are balance changes:
- **(these are all off by default)**
- Halve the effect of attack speed boosts for the clay templar minigun
- Make the lunar wisp minigun duration not lower with attack speed
- - Halve the effect of attack speed boosts for the lunar wisp minigun
- Make the stone titan laser tick damage not lower with attack speed (now that its laser tick rate can use attack speed)

## Before

![before](https://github.com/user-attachments/assets/71a3dd6e-3ab5-402d-9e2c-53492cc6b4ea)

## After

![after](https://github.com/user-attachments/assets/00d86ea2-31a8-409f-99ba-d61e50ec973a)


### Known Issues

- Mithrix's hammer slam's ground explosion sometimes doesn't happen at VERY high attack speeds
- - Probably isn't possible to have happen in any normal vanilla or modded situations, AFAIK you'd have to voluntarily give Mithrix a bajillion attack speed to see it happen
- Mithrix's hammer side swipe's sound doesn't scale with attack speed
- - Currently not sure how I would fix it