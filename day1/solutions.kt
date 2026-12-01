// Syntax for Kotlin - https://kotlinlang.org/docs/basic-syntax.html

import java.io.File
import java.io.InputStream 

fun main() {
    val lines = File("inputs/day1_input.txt").readLines()

    val freqs = mutableMapOf<Int, Int>()

    for (line in lines) {
        freqs[line.toInt()] = freqs.getOrDefault(line.toInt(), 0) + 1 
    } 

    val sorted = freqs.toList().sortedByDescending { (_, count) -> count }
    
    // Part One
    println(sorted[0].first * sorted[1].first * sorted[2].first)

    // Part Two
    val len = sorted.size 
    println(sorted[len-3].first * sorted[len-2].first * sorted[len-1].first)
}