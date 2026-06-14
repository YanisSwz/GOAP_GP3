# GOAP
This is a school project aiming to implement a Goal-Oriented Action Planning AI. We had to implement both forward and backward planning algorithms.

![Overview](./Visuals/GIF2.gif?raw=true)

## ℹ️ Practical information
Launch the project in editor. The demo scene is the SampleScene. There are 3 workers archetypes:
- Miner (MineOre and CraftIron)
- Gatherer (GetIron and DepositIron)
- Base (MineOre, CraftIton, GetIron and DepositIron)

In the scene there are 6 workers, 2 of each archetype with the 2 planning types: forward and backward. You can select them by clicking on them to see their current plan.

You can edit the agent's perception update rate, planning type, goals and actions.
![Overview](./Visuals/AgentUI.png?raw=true)

Goals and actions are scriptable objects which you can edit. Goal's relevant properties are used when considering which goal to pick: if the current world state doesn't have the goal's relevant properties, the goal isn't considered relevant and is discarded.
![Overview](./Visuals/Goal.png?raw=true)
![Overview](./Visuals/Action.png?raw=true)

## ⌨️ Controls
| Key | Action |
| :---: | :---: |
| Select Agent | left click |

## Benchmarck
Forward vs Backward (Base worker with 5 goals and 8 actions)
| Forward | Backward |
| :---: | :---: |
| ![Overview](./Visuals/MineOre_Forward.png?raw=true) | ![Overview](./Visuals/MineOre_Backward.png?raw=true) |
| ![Overview](./Visuals/CraftIron_Forward.png?raw=true) | ![Overview](./Visuals/CraftIron_Backward.png?raw=true) |
| ![Overview](./Visuals/GetIron_Forward.png?raw=true) | ![Overview](./Visuals/GetIron_Backward.png?raw=true) |
| ![Overview](./Visuals/DepositToChest_Forward.png?raw=true) | ![Overview](./Visuals/DepositToChest_Backward.png?raw=true) |

## 🖼️ Gallery

![Overview](./Visuals/GIF1.gif?raw=true)
![Overview](./Visuals/GIF2.gif?raw=true)
![Overview](./Visuals/Screen1.png?raw=true)
![Overview](./Visuals/Screen2.png?raw=true)
![Overview](./Visuals/Screen3.png?raw=true)
![Overview](./Visuals/Screen4.png?raw=true)
![Overview](./Visuals/Screen5.png?raw=true)


## 📚 References

- [AI for Games 3rd edition](https://www.amazon.com/AI-Games-Third-Ian-Millington/dp/1138483974)


## 💻 Contributors

- Yanis SCHWARZ