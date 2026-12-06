/*
Commands in order:
Set-Location "code path"
swiftc .\day5\solution.swift -o .\day5\solution.exe
.\day5\solution.exe
*/

import Foundation

// Having not used swift before, I really like this argument labels idea
func applyButton(_ token: Substring, to value: Int) -> Int {
    if token == "oct" {
        return Int(String(value, radix: 8)) ?? value
    }
    if token == "bksp" {
        return value / 10
    }
    if token.hasPrefix("*") {
        guard let factor = Int(token.dropFirst()) else {
            return value
        }
        let (result, overflow) = value.multipliedReportingOverflow(by: factor)
        return overflow ? value : result
    }
    if token.hasPrefix("/") {
        if let divisor = Int(token.dropFirst()), divisor != 0 {
            return value / divisor
        }
        return value
    }
    if let range = token.range(of: "->") {
        let source = String(token[..<range.lowerBound])
        let destination = String(token[range.upperBound...])
        if source.count == 1, destination.count == 1 {
            let result = String(value).replacingOccurrences(of: source, with: destination)
            return Int(result) ?? value
        }
    }
    let digits = String(token)
    let result = value == 0 ? digits : "\(value)\(digits)"
    return Int(result) ?? value
}

// Read file & get individual buttons
let text = try! String(contentsOfFile: "day5/inputs/day5_input.txt", encoding: .utf8)

let buttons = text
    .replacingOccurrences(of: "[", with: "")
    .replacingOccurrences(of: "]", with: "")
    .split(whereSeparator: \.isWhitespace)

let maximumDisplayValue = 9_999

func reachableValues(maxPresses: Int?) -> Set<Int> {
    var reachable: Set<Int> = [0]
    var currentValues = [0]
    var presses = 0

    while !currentValues.isEmpty {
        if let maxPresses = maxPresses, presses >= maxPresses {
            break
        }

        // Build the values reachable with one more button press.
        var nextValues = [Int]()
        for value in currentValues {
            for button in buttons {
                let candidate = applyButton(button, to: value)
                let nextValue = candidate <= maximumDisplayValue ? candidate : value
                if reachable.insert(nextValue).inserted {
                    nextValues.append(nextValue)
                }
            }
        }
        currentValues = nextValues
        presses += 1
    }

    return reachable
}

print(reachableValues(maxPresses: 3).reduce(0, +))
print(reachableValues(maxPresses: nil).reduce(0, +))