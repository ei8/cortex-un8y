# Un8y

**An IDE for building and running neuroAI apps.**

![Version](https://img.shields.io/badge/version-0.2.0-blue)
![.NET](https://img.shields.io/badge/.NET-8.0--windows-512BD4)
![Platform](https://img.shields.io/badge/platform-Windows-0078D6)
[![License AGPL v3](https://img.shields.io/badge/license-AGPL--3.0-green)](LICENSE)

[![Developed By Humans, Not by AI](Developed-By-Humans-Not-By-AI-Badge-white.png)](https://notbyai.fyi/hi/un8y/)

Un8y is a Windows desktop application for working with spiking neural networks. You add a component to a project, open the network behind it, run it, and watch individual neurons trigger and fire in real time.

It comes with two kinds of sample apps.

- The **Calculator** adds, subtracts, multiplies and divides using a network of neurons.
- The **Dish** is a 2D environment where worms, each steered by its own network, forage for food.

## Demo

[![Watch the Un8y calculator demo](https://img.youtube.com/vi/isHG_V5LDk8/maxresdefault.jpg)](https://youtu.be/isHG_V5LDk8)

*Click the image to watch the calculator being set up and run (about 5 minutes).*

## Features

- **Live network graph** where neurons and their connections change color as they trigger and fire.
- **Neuron tree** to list, filter and select neurons, then fire the ones you choose.
- **Built-in worksheets** with networks for logic gates, arithmetic, comparison and sequences.
- **Adjustable speed** to slow a run down and follow each spike, or speed it up to get the result.
- **IDE-style workspace** with dockable Project Explorer, Properties, Toolbox and Output windows, plus side-by-side views.

## Install

1. Install the [.NET 8 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/8.0) if you don't have it already.
2. Download `net8.0-windows.zip` from the newest version on the [Releases](https://github.com/ei8/cortex-un8y/releases) page.
3. Extract the zip and open `Un8y.exe`.

## Calculator tutorial

This example shows neurons doing math. You can watch each step as the network works out the answer.

**Calculate something**

1. Choose **File > New Project** (<kbd>Ctrl</kbd>+<kbd>N</kbd>).
2. Choose **Project > Add Calculator**.
3. Enter two positive whole numbers and select **Add**, **Subtract**, **Multiply** or **Divide**.
4. Press **▶︎ Play** (<kbd>F5</kbd>), the green triangle at the top left of the window. The result appears when the network finishes. For division, the second result box shows the remainder.

**Watch the network do it**

1. In **Project Explorer**, select **Worksheet - Calculator**.
2. Choose **View > Code > Graph** (<kbd>Shift</kbd>+<kbd>F7</kbd>). The graph opens as a wide, flat strip.
3. Choose **Window > New Vertical Document Group** to see the calculator and the graph side by side.
4. To make the graph readable, click the layout settings icon in the graph toolbar, set **Layout method** to `IcrementalLayout` and click **OK**.
5. Use the magnifying glass icons to zoom, the hand icon to move around and the house icon to return to the full view.
6. Click an empty area of the graph to select it, then press **▶︎ Play** to start showing activity.
7. Select **Calculator1** in **Project Explorer**. Change the number in the box beside **▶︎ Play** to `2000` and press **▶︎ Play** again.

The number is the interval between steps in milliseconds. A larger number runs slower. Division can take about a minute at the default of `500`.

### Reading the graph

| Color | Meaning |
| --- | --- |
| Silver | Inactive |
| Gold | Triggered (received a signal) |
| Green | Input neuron fired |
| Blue | Intermediate neuron fired |
| Red | Output neuron fired |

A darker shade means the neuron fired a moment ago. The numbers on the lines show how strong each connection is. A minus sign means it holds the next neuron back from firing. You can adjust how long activity stays visible in the graph's **Settings** in the Properties window.

## More to try

### Worms in a dish

This example shows neurons controlling behavior. The worm senses smells and edges with its nose, and its network decides which way to turn.

1. In a project, choose **Project > Add Dish**.
2. In **Project Explorer**, select the new dish. Then open the **Toolbox** on the left edge of the window and click **Food**.
3. Choose **Tools > Initialize Avatar...** and close the prompt. This adds a worm with a built-in network. The URL is not used in this version.
4. Select the dish in **Project Explorer** again and press **▶︎ Play**.

Food gives off odor particles that the worm can smell. When its nose touches one, or touches the edge of the dish, the matching neurons fire and can make the worm turn.

### Worksheets

Worksheets are built-in networks you can open and run. Select a dish in **Project Explorer**, click **Worksheet** in the Toolbox and enter a number from the list.

Try adding two numbers.

1. Enter `7` to add the **Addition - Dynamic** worksheet.
2. Select it in **Project Explorer** and choose **View > Code > Tree** (<kbd>F7</kbd>) to list its neurons.
3. Click the arrow beside the green **Start Process** icon and choose **Addition > Dynamic**.
4. Enter two binary numbers separated by a comma, such as `101,11`. The answer, `1000`, appears in the **Output** window.

You can also choose which neurons to fire. Check them in the list and click the lightning icon (**Spike**).

## License

Un8y is licensed under the [GNU Affero General Public License v3.0](LICENSE).
