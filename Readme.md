# Smart Utility Billing Calculator

A Windows Forms application that calculates utility bills for water and electricity consumption, demonstrating core C# concepts including arrays, control structures, and coding conventions.

## Project Overview

This lab exercise implements a **Smart Utility Billing System** that processes meter readings and generates detailed billing reports with tax calculations and usage tier classification.

## Features

- **Flexible Meter Reading Input**: Parse comma-separated values with automatic whitespace trimming
- **Dual Utility Support**: Calculate charges for both water (m³) and electricity (kWh)
- **Smart Usage Tiering**: Classify accounts as "Standard" or "High Usage" based on consumption thresholds
- **Tax Calculation**: Automatic 12% tax computation on subtotals
- **Formatted Output**: Currency-formatted billing reports with detailed breakdowns
- **Preset Data**: Quick-load sample data for testing
- **Input Validation**: Comprehensive error checking and user-friendly feedback


## Architecture

### **BillingEngine.cs**
- `ParseMeterReadings()` - Parses comma-separated meter readings
- `GetTotalConsumption()` - Sums consumption values
- `CalculateUtilityCharge()` - Computes charges based on rates
- `DetermineUsageTier()` - Classifies usage level
- `ProcessBilling()` - Orchestrates full billing calculation

### **Form1.cs**
- Input fields for account name and meter readings
- Display of billing rates and results
- Event handlers for processing, clearing, and preset data
- Formatted output rendering

## Billing Configuration

**Default Configurations**
- Base Service Charge   = ₱150.00
- Water Rate            = ₱21.67/m³
- Electricity Rate      = ₱14.48/kWh
- Tax Rate              = 12% of Subtotal
- High Usage Threshold  = 300 of combined units

**Calculation:**
Water Charge:       18 × ₱21.67 = ₱390.06 
Electricity Charge: 160 × ₱14.48 = ₱2,316.80 
Base Charge:        ₱150.00 
───────────────────────────────── 
Subtotal:           ₱2,856.86 
Tax (12%):          ₱342.82 
───────────────────────────────── 
TOTAL DUE:          ₱3,199.68 
Usage Tier:         High Usage (178 > 300? No → Standard)

## How to Use

### Input Format
1. **Account Name**: Enter customer name
2. **Water Meter Readings**: Comma-separated values (e.g., `5.2, 8.4, 4.4`)
3. **Electricity Readings**: Comma-separated values (e.g., `50.5, 65.0, 44.5`)

### Processing
- Click **"Process Billing"** button to calculate charges
- Spacing variations are automatically handled: `4.2 , 5.5,  6.1` ✓

### Quick Test
- Use **Preset 1**, **Preset 2**, or **Preset 3** buttons to auto-populate sample data
- Click **"Clear"** to reset all fields

## Output Report

The output displays:
- Account information and usage tier
- Individual meter readings (water & electricity)
- Total consumption and charges per utility
- Base service charge
- Subtotal and tax breakdown
- **Final amount**

## Questions

1. Why declare TAX_RATE as private const instead of a variable?
- Declaring TAX_RATE as a private constant prevents accidental modification at runtime

2. When would List<T> be better than double[]?
- The List<> would be better if your billing system needed dynamic meter readings like:
    - THe user can add readings anytime (not fixed upfront)
    - Need to remove/insert readings between existing ones

3. Ternary vs. if-else: Readability & Compilation?
- Ternary is more concise, expression-based, compiles to same Intermediate Language as if-else 
    and if-else is a more readable for complex multi-branch logic. 
    Use ternary for simple binary choices; use if-else for multi-way logic.

## Credits
===============================
- Created By: Jude Carlo Sy
- CPE 121(12669)
===============================