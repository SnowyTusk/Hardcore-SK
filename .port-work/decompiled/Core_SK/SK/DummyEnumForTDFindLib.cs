using System;

namespace SK;

[Flags]
public enum DummyEnumForTDFindLib
{
	Selectable = 1,
	Everyone = 2,
	Items = 4,
	Buildings = 8,
	Plants = 0x10,
	Natural = 0x20,
	Junk = 0x40,
	All = 0x80,
	Inventory = 0x100,
	Haulables = 0x200,
	Mergables = 0x400,
	FilthInHomeArea = 0x800
}


