input = File.read(File.join(__dir__, "inputs", "day8_input.txt"))

# Get the seed and numbers from the input text
seed = input[/Seed:\s*(\w+)/, 1]
# to_i changes the number from text into a number 
password_start = input[/Password start:\s*(\d+)/, 1].to_i
password_length = input[/Password length:\s*(\d+)/, 1].to_i

def character_at(index, seed)
  # Keep tracing the letter back until its position is inside the seed.
  while index >= seed.length
    # Each step adds its step number of letters, so the string grows by 1, then 2, then 3...
    # Jump ahead by doubling until we know the needed step is no higher than "step"
    step = 1
    step *= 2 while seed.length + step * (step + 1) / 2 <= index

    # Check the middle step and keep the half that contains the answer
    # When this loop ends, "low" is the step that added this letter
    low = step / 2
    high = step
    while low < high
      middle = (low + high) / 2
      if seed.length + middle * (middle + 1) / 2 > index
        high = middle
      else
        low = middle + 1
      end
    end

    # This letter was copied from an earlier position in reverse order
    # Change "index" to that earlier position and look it up again
    previous_length = seed.length + (low - 1) * low / 2
    index = 2 * low - 2 - (index - previous_length)
  end

  # Once the position is inside the seed, return its letter
  seed[index]
end

# times repeats number of times of length; map collects the letters and join combines them
password = password_length.times.map do |offset|
  character_at(password_start - 1 + offset, seed)
end.join
puts password

# Part two
password_start += 100_000_000_000_000
password = password_length.times.map do |offset|
  character_at(password_start - 1 + offset, seed)
end.join
puts password
