# MeuNome.DevKit
Biblioteca de funcionalidades reutilizáveis para aplicações .NET.
## Instalação
dotnet add package MeuNome.DevKit
## Funcionalidades
### StringExtensions
using DevKit.Extensions;
var name = "abimael";
var capitalized = name.Capitalize();
var numbers = "123.456-789".OnlyNumbers();
### DateTimeExtensions
using DevKit.Extensions;
var weekend = DateTime.Now.IsWeekend();
var age = new DateTime(1995, 10, 10).CalculateAge();
### CpfValidator
using DevKit.Validators;
var valid = CpfValidator.IsValid("529.982.247-25");
## Compatibilidade
.NET 11.0
## Licença
MIT