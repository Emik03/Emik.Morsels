// SPDX-License-Identifier: MPL-2.0
#if !NET452_OR_GREATER && !NETSTANDARD1_4_OR_GREATER && !NETCOREAPP
// ReSharper disable CheckNamespace ClassNeverInstantiated.Global RedundantUsingDirective.Global
global using AllowNullAttribute = NullGuard.AllowNullAttribute;

namespace NullGuard;

using static AttributeTargets;

/// <summary>Prevents the injection of null checking (implicit mode only).</summary>
[AttributeUsage(Parameter | ReturnValue | Property)]
sealed partial class AllowNullAttribute : Attribute;
#endif
