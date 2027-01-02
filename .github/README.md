## jcdcdev.Eco.Signs

[![Latest version on Github](https://badgen.net/github/tag/jcdcdev/jcdcdev.Eco.Signs?color=3a93b4&label=Mod)](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/latest)

This mod extends the awesome Over9000SignPowerMod by adding patterns that I find useful on my server.

## Install Steps

- Download the latest version of this mod from [mod.io](https://mod.io/g/eco/m/jcdcdevecosigns)
- Download the latest version of `jcdcdev.Eco.Core` from [mod.io](https://mod.io/g/eco/m/jcdcdevecocore)
- Download the latest version of `Over9000SignPowerMod` from [mod.io](https://mod.io/g/eco/m/over9000signpowermod)
- Extract each zip
- Go to your Server's root folder
- Copy the extracted content to `./Mods/UserCode`
- Start the server

### Instructions

- Place a sign
- Enter one of the patterns below
- Look at the sign
- Run `/sign register`
- Run `/sign stop` to make changes or to move sign

## Available Patterns

### Online Player Count

`</onlineCount>`

![Online player count sign showing PLAYERS ONLINE 1](https://github.com/jcdcdev/jcdcdev.Eco.Signs/blob/main/docs/screenshots/onlineCount.png?raw=true)

### Bank Account Balance

Displays the bank account balance for the specified player.

`</bankAccount playerName currency i n>`

![Bank account balance sign showing EcoCoin and 100.00](https://github.com/jcdcdev/jcdcdev.Eco.Signs/blob/main/docs/screenshots/bankAccount.png?raw=true)

#### Settings

- **playerName** - required - name of the player
- **currency** - currency to display - required if player holds multiple currencies
- **i** - include an icon
- **n** - include the currency name

### Calorie Cost

Displays the average cost of 1000 calories across all food items currently for sale. Updates every 10 seconds.

`</calorieCost>`

![Calorie cost sign showing 1000 CALORIES and 8.50](https://github.com/jcdcdev/jcdcdev.Eco.Signs/blob/main/docs/screenshots/calorieCount.png?raw=true)

#### Settings

These can be added/removed to your preference

- **oos** - includes out of stock items
- **id** - id of the store - only includes products for sale at that store

### Store Stock (Icons)

Displays items as icons for a given store!

![Store stock sign cycling through sell offers with stock and price](https://github.com/jcdcdev/jcdcdev.Eco.Signs/blob/main/docs/screenshots/store.gif?raw=true)

`</store id oos sell buy price stock>`

#### Settings

- **id** - required - id of the store

These can be added/removed to your preference

- **oos** - shows out of stock items
- **sell** - only display items for sale
- **buy** - only display items the store will buy
- **price** - display the price
- **stock** - display the stock level

### Money Supply

Displays currency circulation and total supply.

`</moneySupply>`

Shows total currency in circulation across all currencies.

![Money supply sign showing total currency in circulation 100.00](https://github.com/jcdcdev/jcdcdev.Eco.Signs/blob/main/docs/screenshots/moneySupplyTotal.png?raw=true)

`</moneySupply currencyName>`

Shows circulation and total supply for one currency.

![Money supply sign showing EcoCoin circulation 100.00 and total supply 100.00](https://github.com/jcdcdev/jcdcdev.Eco.Signs/blob/main/docs/screenshots/moneySupply.png?raw=true)

#### Settings

- **currencyName** - optional - name of the currency to display

### Currency Count

Displays the number of active currencies.

`</currencyCount>`

![Currency count sign showing 2](https://github.com/jcdcdev/jcdcdev.Eco.Signs/blob/main/docs/screenshots/currencyCount.png?raw=true)

### Market Price

Displays the cheapest selling price and best buying price for an item across all stores. Prices update when Core refreshes store data.

`</marketPrice item>`

![Market price sign showing Tomato sell 1.25 and buy 0.60](https://github.com/jcdcdev/jcdcdev.Eco.Signs/blob/main/docs/screenshots/marketPrice.png?raw=true)

`</marketPrice item sell>`

![Market price sign showing Tomato sell 1.25](https://github.com/jcdcdev/jcdcdev.Eco.Signs/blob/main/docs/screenshots/marketPriceSell.png?raw=true)

`</marketPrice item buy>`

![Market price sign showing Tomato buy 0.60](https://github.com/jcdcdev/jcdcdev.Eco.Signs/blob/main/docs/screenshots/marketPriceBuy.png?raw=true)

#### Settings

- **item** - required - item name or type name, for example `Tomato` or `TomatoItem`
- **sell** - optional - show only the cheapest selling price
- **buy** - optional - show only the best buying price

### Store Count

Displays the number of stores.

`</storeCount>`

![Store count sign showing 2](https://github.com/jcdcdev/jcdcdev.Eco.Signs/blob/main/docs/screenshots/storeCount.png?raw=true)

### Store Summary

Displays the number of selling offers, buying offers and out of stock offers for a store.

`</storeSummary id>`

![Store summary sign showing selling 5, buying 2 and out of stock 1](https://github.com/jcdcdev/jcdcdev.Eco.Signs/blob/main/docs/screenshots/storeSummary.png?raw=true)

#### Settings

- **id** - required - id of the store

### Settlement Stats

Displays population, citizen count, culture boost and treasury balance for a settlement.

`</settlement name>`

![Settlement stats sign showing population 6, citizens 6, culture boost 0.00 and treasury 250.00](https://github.com/jcdcdev/jcdcdev.Eco.Signs/blob/main/docs/screenshots/settlementStats.png?raw=true)

`</settlement name population>`

Shows only the settlement population.

![Settlement population sign showing 6](https://github.com/jcdcdev/jcdcdev.Eco.Signs/blob/main/docs/screenshots/settlementPopulation.png?raw=true)

#### Settings

- **name** - required - name of the settlement
- **population** - optional - show only the settlement population

### Power Grid

Displays stored energy, capacity, supply, demand and efficiency.

`</powerGrid>`

Shows totals for all power grids combined.

`</powerGrid id>`

Shows one grid when there are several. Use the object id of any object connected to the grid.

![Power grid sign showing stored 50.0/100.0, supply 80.0, demand 100.0 and efficiency 80%](https://github.com/jcdcdev/jcdcdev.Eco.Signs/blob/main/docs/screenshots/powerGrid.png?raw=true)

#### Settings

- **id** - optional - object id of any object connected to the grid

### How to get store id

1. Look/aim at the store
2. Run `/sign CopyObjectId`
3. Paste where you see id in the examples above

## Feedback

Leave a comment if you have any suggestions or feature requests.

### Suggest a sign in game

Run `/sign suggest <your sign idea>` in game. The command copies a prefilled GitHub sign suggestion link to your clipboard and shows a clickable link in chat.

## Version Table
| Version | Core Version | Game Version |
|-----|---------| -----------|
| [14.3.5](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/14.3.5) | [14.3.3](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/14.3.3) | 14.3.3 |
| [14.3.4](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/14.3.4) | [14.3.3](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/14.3.3) | 14.3.3 |
| [14.3.3](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/14.3.3) | [14.3.3](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/14.3.3) | 14.3.3 |
| [14.3.2](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/14.3.2) | [14.3.2](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/14.3.2) | 14.3.2 |
| [14.3.1](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/14.3.1) | [14.3.1](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/14.3.1) | 14.3.1 |
| [14.3.0](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/14.3.0) | [14.3.0](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/14.3.0) | 14.3 |
| [14.2.1](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/14.2.1) | [14.2.1](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/14.2.1) | 14.2.1 |
| [14.2.0](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/14.2.0) | [14.2.0](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/14.2.0) | 14.2 |
| [14.1.1](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/14.1.1) | [14.1.1](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/14.1.1) | 14.1.1 |
| [14.1.0](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/14.1.0) | [14.1.0](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/14.1.0) | 14.1 |
| [14.0.3](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/14.0.3) | [14.0.3](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/14.0.3) | 14.0.3 |
| [14.0.2](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/14.0.2) | [14.0.2](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/14.0.2) | 14.0.2 |
| [14.0.1](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/14.0.1) | [14.0.1](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/14.0.1) | 14.0.1 |
| [14.0.0](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/14.0.0) | [14.0.0](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/14.0.0) | 14.0 |
| [13.0.4](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/13.0.4) | [13.0.4](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/13.0.4) | 13.0.4 |
| [13.0.3](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/13.0.3) | [13.0.3](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/13.0.3) | 13.0.3 |
| [13.0.2](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/13.0.2) | [13.0.2](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/13.0.2) | 13.0.2 |
| [13.0.1](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/13.0.1) | [13.0.1](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/13.0.1) | 13.0.1 |
| [13.0.0](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/13.0.0) | [13.0.0](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/13.0.0) | 13.0 |
| [12.0.8](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/12.0.8) | [12.0.7](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/12.0.7) | 12.0.7 |
| [12.0.7](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/12.0.7) | [12.0.6](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/12.0.6) | 12.0.6 |
| [12.0.6](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/12.0.6) | [12.0.5](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/12.0.5) | 12.0.5 |
| [12.0.5](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/12.0.5) | [12.0.4](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/12.0.4) | 12.0.4 |
| [12.0.4](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/12.0.4) | [12.0.3](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/12.0.3) | 12.0.3 |
| [12.0.3](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/12.0.3) | [12.0.2](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/12.0.2) | 12.0.2 |
| [12.0.2](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/12.0.2) | [12.0.1](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/12.0.1) | 12.0.1 |
| [12.0.1](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/12.0.1) | [12.0.0](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/12.0.0) | 12.0 |
| [12.0.0](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/12.0.0) | [12.0.0](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/12.0.0) | 12.0 |
| [11.1.9](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/11.1.9) | [11.1.9](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/11.1.9) | 11.1.9 |
| [11.1.8](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/11.1.8) | [11.1.8](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/11.1.8) | 11.1.8 |
| [11.1.7](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/11.1.7) | [11.1.7](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/11.1.7) | 11.1.7 |
| [11.1.6](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/11.1.6) | [11.1.6](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/11.1.6) | 11.1.6 |
| [11.1.5](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/11.1.5) | [11.1.5](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/11.1.5) | 11.1.5 |
| [11.1.4](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/11.1.4) | [11.1.4](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/11.1.4) | 11.1.4 |
| [11.1.3](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/11.1.3) | [11.1.3](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/11.1.3) | 11.1.3 |
| [11.1.2](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/11.1.2) | [11.1.2](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/11.1.2) | 11.1.2 |
| [11.1.13](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/11.1.13) | [11.1.13](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/11.1.13) | 11.1.13 |
| [11.1.12](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/11.1.12) | [11.1.12](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/11.1.12) | 11.1.12 |
| [11.1.11](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/11.1.11) | [11.1.11](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/11.1.11) | 11.1.11 |
| [11.1.10](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/11.1.10) | [11.1.10](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/11.1.10) | 11.1.10 |
| [11.1.1](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/11.1.1) | [11.1.1](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/11.1.1) | 11.1.1 |
| [11.1.0](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/11.1.0) | [11.1.0](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/11.1.0) | 11.1 |
| [11.0.8](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/11.0.8) | [11.0.7](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/11.0.7) | 11.0.6 |
| [11.0.7](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/11.0.7) | [11.0.6](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/11.0.6) | 11.0.5 |
| [11.0.6](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/11.0.6) | [11.0.5](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/11.0.5) | 11.0.4 |
| [11.0.5](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/11.0.5) | [11.0.4](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/11.0.4) | 11.0.3 |
| [11.0.4](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/11.0.4) | [11.0.3](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/11.0.3) | 11.0.3 |
| [11.0.3](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/11.0.3) | [11.0.2](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/11.0.2) | 11.0.2 |
| [11.0.2](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/11.0.2) | [11.0.1](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/11.0.1) | 11.0.1 |
| [11.0.1](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/11.0.1) | [11.0.1](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/11.0.1) | 11.0.1 |
| [11.0.0](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/11.0.0) | [11.0.0](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/11.0.0) | 11.0 |
| [0.5.2](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/0.5.2) | [0.5.2](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/0.5.2) | 10.2.3 |
| [0.5.1](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/0.5.1) | [0.5.1](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/0.5.1) | 10.2.2 |
| [0.5.0](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/0.5.0) | [0.5.0](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/0.5.0) | 10.2.1 |
| [0.4.1](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/0.4.1) | [0.4.1](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/0.4.1) | 10.1 |
| [0.4.0](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/0.4.0) | [0.4.0](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/0.4.0) | 10.0 |
| [0.3.0](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/0.3.0) | [0.3.0](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/0.3.0) | 9.7.10 |
| [0.2.2](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/0.2.2) | [0.2.0](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/0.2.0) | 9.7.10 |
| [0.2.1](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/0.2.1) | [0.1.5](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/0.1.5) | 9.7.10 |
| [0.2.0](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/0.2.0) | [0.1.4](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/0.1.4) | 9.7.10 |
| [0.1.1](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/0.1.1) | N/A | 9.7.10 |
| [0.1.0](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/0.1.0) | N/A | 9.7.10 |
| [](https://github.com/jcdcdev/jcdcdev.Eco.Signs/releases/tag/) | [](https://github.com/jcdcdev/jcdcdev.Eco.Core/releases/tag/) |  |
