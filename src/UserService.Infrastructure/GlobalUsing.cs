// Package
global using System.Text.Json;
global using Confluent.Kafka;
global using System.Reflection;
global using Microsoft.Extensions.Hosting;
global using Microsoft.Extensions.Logging;
global using Microsoft.Extensions.Options;
global using Microsoft.Extensions.DependencyInjection;
global using MediatR;
// Assembly
global using UserService.Contract.EventBus.Abstractions;
global using UserService.Contract.EventBus.Abstractions.Message;
global using UserService.Contract.SettingOptions;

