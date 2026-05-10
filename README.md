# Ollama Model Manager

A simple Windows Forms app to view and stop running Ollama models.

## Purpose

When working with local LLMs via Ollama, sometimes models get stuck running in the background. This lightweight tool provides a quick GUI to see what's running and stop any model with one click.

## Requirements

- Windows
- [.NET 10 Runtime](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Ollama](https://ollama.com) installed and running

## Usage

Run `publish\OllamaManager.exe`

The app automatically refreshes the model list every 5 seconds. Select a running model and click **Stop** to kill it.

## Features

- Lists all currently running Ollama models
- Auto-refreshes every 5 seconds
- Manual refresh button
- One-click model stopping via `ollama stop`