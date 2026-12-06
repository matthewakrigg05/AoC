// Rust docs: https://doc.rust-lang.org/book/title-page.html

use std::fs::File;
use std::io::{self, BufRead, BufReader};

fn main() -> io::Result<()> {
    // Open the input file and read it.
    let file = File::open("inputs/day4_input.txt")?;
    let reader = BufReader::new(file);

    // Accumulate the minimum instruction count across every barcode.
    let mut total = 0;

    for line in reader.lines() {
        let barcode = line?;
        let length = barcode.len();
        let chars: Vec<char> = barcode.chars().collect();

        // Try each possible instruction-list length, starting with the smallest.
        let minimum = (1..=length)
            .find(|&period| {
                // Each position in a repeating sequence must contain only one known color.
                (0..period).all(|position| {
                    (position..length)
                        .step_by(period)
                        .filter_map(|index| {
                            // Question marks can become any color, so ignore them.
                            if chars[index] == '?' {
                                None
                            } else {
                                Some(chars[index])
                            }
                        })
                        .collect::<Vec<char>>()
                        .iter()
                        .all(|&color| {
                            // Every known value at this position must match the first known value.
                            chars[position..length]
                                .iter()
                                .step_by(period)
                                .filter(|&&value| value != '?')
                                .all(|&value| value == color)
                        })
                })
            })
            .unwrap_or(1);

        total += minimum;
    }
    
    println!("{}", total);
    Ok(())
}


