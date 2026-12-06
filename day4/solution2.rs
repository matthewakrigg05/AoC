// Rust docs: https://doc.rust-lang.org/book/title-page.html

use std::fs::File;
use std::io::{self, BufRead, BufReader};

fn main() -> io::Result<()> {
    // Open the input file and prepare to read every line.
    let file = File::open("inputs/day4_input.txt")?;
    let reader = BufReader::new(file);

    // Combine all lines to turn the document back into one giant barcode.
    let mut barcode = String::new();
    for line in reader.lines() {
        barcode.push_str(line?.trim());
    }

    let chars: Vec<char> = barcode.chars().collect();

    // Find the smallest repeating period that does not conflict with known colors.
    let minimum = (1..=chars.len())
        .find(|&period| {
            (period..chars.len()).all(|index| {
                // A pair is compatible if either value is unknown or the colors match.
                chars[index] == '?' || chars[index - period] == '?' || chars[index] == chars[index - period]
            })
        })
        .unwrap_or(1);

    println!("{}", minimum);
    Ok(())
}


