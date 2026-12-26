# Un8y

**An IDE for building and running neuroAI apps.**

![Version](https://img.shields.io/badge/version-0.2.0-blue)
![.NET](https://img.shields.io/badge/.NET-8.0--windows-512BD4)
![Platform](https://img.shields.io/badge/platform-Windows-0078D6)
[![License AGPL v3](https://img.shields.io/badge/license-AGPL--3.0-green)](LICENSE)

Un8y is a Windows desktop application for working with spiking neural networks. You add a component to a project, open the network behind it, run it, and watch individual neurons trigger and fire in real time.

It comes with two kinds of sample apps.

- The **Calculator** adds, subtracts, multiplies and divides using a network of neurons.
- The **Dish** is a 2D environment where worms, each steered by its own network, forage for food.

## Demo

[![Watch the Un8y calculator demo](https://img.youtube.com/vi/isHG_V5LDk8/maxresdefault.jpg)](https://youtu.be/isHG_V5LDk8)

*Click the image to watch the calculator being set up and run (about 5 minutes).*

## Features

- **Live network graph** where neurons and their connections change color as they trigger and fire.
- **Neuron tree** to list, filter and select neurons, then spike them by hand.
- **Ready-made worksheets** with networks for logic gates, arithmetic, comparison and sequences.
- **Adjustable speed** to slow a run down and follow each spike, or speed it up to get the result.
- **IDE-style workspace** with dockable Project Explorer, Properties, Toolbox and Output windows, plus split document groups.
- **Activity log** in the Output window, with selectable log levels.

## Getting started

### Requirements

- Windows
- [.NET 10 SDK](https://dotnet.microsoft.com/download) or later. The app targets .NET 8, but the code uses newer C# language features.
- [.NET 8 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/8.0)

### 1. Get the source

```powershell
git clone https://github.com/ei8/cortex-un8y.git
```

### 2. Build the ei8 packages

Un8y needs `ei8.Cortex.Coding.d23` 0.2.5, which in turn needs `ei8.Cortex.Coding.Spiker` 0.2.1. If these versions are not yet on NuGet.org, build them from source into a local package folder. Run this from the folder that contains `cortex-un8y`.

```powershell
git clone https://github.com/ei8/cortex-coding-spiker.git
git clone https://github.com/ei8/cortex-coding-d23.git

mkdir ei8-packages
dotnet nuget add source "$PWD\ei8-packages" --name ei8-local

dotnet pack cortex-coding-spiker\src\main\Spiker.csproj -c Release -o ei8-packages
dotnet pack cortex-coding-d23\src\main\d23.csproj -c Release -o ei8-packages
```

### 3. Run Un8y

```powershell
cd cortex-un8y\src\main\Port.Adapter\UI\Views\WinForms
dotnet run
```

Run it from this folder, because `customSettings.json` is loaded from the current directory.

To use Visual Studio instead, open `src\ei8-Cortex-Un8y-WinForms-Master.sln` and press <kbd>F5</kbd>.

## Calculator tutorial

This example shows neurons doing exact math. You can watch each step as the network works out the answer.

**Calculate something**

1. Choose **File > New Project** (<kbd>Ctrl</kbd>+<kbd>N</kbd>).
2. Choose **Project > Add Calculator**.
3. Enter two positive whole numbers and select **Add**, **Subtract**, **Multiply** or **Divide**.
4. Press **▶︎ Play** (<kbd>F5</kbd>), the green triangle at the top left of the window. The result appears when the network finishes. For division, the second result box shows the remainder.

**Watch the network do it**

1. In **Project Explorer**, select **Worksheet - Calculator**.
2. Choose **View > Code > Graph** (<kbd>Shift</kbd>+<kbd>F7</kbd>). The graph opens as a wide, flat strip.
3. To make it readable, click the layout settings icon (second from the right in the graph toolbar), set **Layout method** to `IcrementalLayout` (spelled this way in the app) and click **OK**.
4. Use the magnifying glass icons to zoom, the hand icon to move around and the house icon to return to the full view.
5. Click an empty area of the graph, then press **▶︎ Play** to start showing activity.
6. Select **Calculator1** in **Project Explorer** so the graph stays in view. Set the time box in the main toolbar to `2000` and press **▶︎ Play** again.

The time box is the interval between steps in milliseconds. A larger number runs slower. At the default of `500`, a division such as 93 ÷ 4 can take about a minute, so use a smaller number such as `20` when you only want the result.

### Reading the graph

| Color | Meaning |
| --- | --- |
| Silver | Inactive |
| Gold | Triggered (received a signal) |
| Green | Input neuron fired |
| Blue | Intermediate neuron fired |
| Red | Output neuron fired |

Darker shades mark recent activity. Connection labels show strength, and a minus sign marks an inhibitory connection. To change how long activity stays visible, click an empty area of the graph and edit **Settings** in the Properties window.

## More to try

### Worms in a dish

This example shows neurons controlling behavior. The worm senses smells and edges with its nose, and its network decides which way to turn.

1. In a project, choose **Project > Add Dish**.
2. In **Project Explorer**, select the new dish. Then open the **Toolbox** on the left edge of the window and click **Food**.
3. Choose **Tools > Initialize Avatar...** and close the prompt. This adds a worm with a built-in network. The URL is not used in this version.
4. Select the dish in **Project Explorer** again and press **▶︎ Play**.

Food gives off odor particles that the worm can smell. When its nose touches one, or touches the edge of the dish, the matching neurons fire and the worm turns.

The Toolbox's **Worm** button loads a worm's network from an ei8 Avatar server instead, using a neurUL query URL. This needs a server that you can reach.

### Worksheets

Select a dish in Project Explorer, click **Worksheet** in the Toolbox and enter the number of the network you want.

| Category | Networks |
| --- | --- |
| Logic | Logic gates |
| Arithmetic | Addition (fast, sequential, dynamic), subtraction, multiplication and division (standard, dynamic) |
| Comparison | Less than, comparator |
| Sequences | Next, biphasic next |

Select the worksheet in Project Explorer and choose **View > Code > Tree** (<kbd>F7</kbd>). Check the neurons you want and click **Spike**, or use **Start Process** to run a whole operation. For arithmetic processes, enter the operands in binary, separated by a comma.

## Configuration

`customSettings.json` contains a list called `Mirrors`, which connects parts of the app to neurons in a network. For example, one entry connects a section of the worm's nose to the neuron that senses it, and another connects a neuron to the worm's turning movement. Each `Url` is a unique ID for a neuron. You only need to change this file if you are connecting your own network.

This entry connects the worm's clockwise turn to its neuron.

```json
{
  "Keys": [ "ei8.Cortex.Un8y.Port.Adapter.UI.Views.Worm+RotationDirection|Clockwise" ],
  "Url": "http://neurul.net/sample/cortex/neurons/93e60d9e-14cc-4e72-823d-c00633b32f01"
}
```

## Related repositories

- [cortex-coding](https://github.com/ei8/cortex-coding) is the core network model
- [cortex-coding-d23](https://github.com/ei8/cortex-coding-d23) is d#, the logic, arithmetic and process networks
- [cortex-coding-spiker](https://github.com/ei8/cortex-coding-spiker) is the spiking engine

## Contributing

Bug reports and suggestions are welcome in [Issues](https://github.com/ei8/cortex-un8y/issues). For code changes, please open a pull request.

## License

Un8y is licensed under the [GNU Affero General Public License v3.0](LICENSE).
