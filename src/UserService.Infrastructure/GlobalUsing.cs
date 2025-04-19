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
global using UserService.Contract.Infrastructure.Services;
global using UserService.Contract.Settings;
global using UserService.Infrastructure.EventBus;
global using UserService.Infrastructure.EventBus.Kafka;
global using UserService.Infrastructure.Services;
global using UserService.Contract.EventBus.Events;
global using UserService.Contract.Common.Constant;

