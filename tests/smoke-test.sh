#!/usr/bin/env bash
set -euo pipefail

if [[ $# -eq 0 ]]; then
  echo "Usage: bash tests/smoke-test.sh <executable> [arguments...]" >&2
  exit 2
fi

# Every target/source pair: choose an input equal to the target factor,
# so the expected output is the source factor in the target unit.
factors=(1000 1000000 1000000000 8000 8000000 8000000000)
labels=(Kbps Mbps Gbps KB/s MB/s GB/s)
output=$(
  {
    for source in "${!factors[@]}"; do
      for target in "${!factors[@]}"; do
        printf '1\n%s\n%s\n%s\ny\n' "$((source + 1))" "${factors[$target]}" "$((target + 1))"
      done
    done
    printf '4\n'
  } | "$@" | tr -d '\r'
)
expected=$(
  for source in "${!factors[@]}"; do
    for target in "${!factors[@]}"; do
      printf 'Converted speed: %s %s\n' "${factors[$source]}" "${labels[$target]}"
    done
  done
)
actual=$(grep '^Converted speed: ' <<< "$output")
diff -u <(printf '%s\n' "$expected") <(printf '%s\n' "$actual")
test "$(grep -cF 'Would you like to perform another conversion?' <<< "$output")" -eq 36
grep -F 'Exiting program...' <<< "$output"
echo 'All 36 source/target combinations passed.'

examples=$(printf '1\n3\n1\n5\ny\n1\n2\n100\n5\ny\n1\n5\n25\n2\ny\n1\n1\n1\n5\ny\n1\n2\n0\n6\ny\n4\n' | "$@" | tr -d '\r')
grep -Fx 'Converted speed: 125 MB/s' <<< "$examples"
grep -Fx 'Converted speed: 12.5 MB/s' <<< "$examples"
grep -Fx 'Converted speed: 200 Mbps' <<< "$examples"
grep -Fx 'Converted speed: 0.000125 MB/s' <<< "$examples"
grep -Fx 'Converted speed: 0 GB/s' <<< "$examples"

stopped=$(printf '1\n2\n80\n5\nmaybe\nn\n' | "$@" | tr -d '\r')
grep -Fx 'Converted speed: 10 MB/s' <<< "$stopped"
grep -F 'Invalid input. Please enter Y or N.' <<< "$stopped"
test "$(grep -cF '=== Speed Converter' <<< "$stopped")" -eq 1

invalid=$(printf 'abc\n99\n1\n99\n1\n2\n-1\n1\n2\nabc\n1\n2\nNaN\n1\n2\nInfinity\n1\n2\n100\n99\n1\n6\n1e308\n1\n4\n' | "$@" | tr -d '\r')
grep -Fx 'Invalid menu input.' <<< "$invalid"
grep -Fx 'Invalid menu option.' <<< "$invalid"
grep -Fx 'Invalid source unit.' <<< "$invalid"
grep -Fx 'Invalid target unit.' <<< "$invalid"
test "$(grep -cFx 'Invalid speed.' <<< "$invalid")" -eq 4
grep -Fx 'Invalid conversion result.' <<< "$invalid"
grep -F 'Exiting program...' <<< "$invalid"

# All 25 decimal data-size pairs.
size_factors=(1 1000 1000000 1000000000 1000000000000)
size_labels=(B KB MB GB TB)
size_output=$(
  {
    for source in "${!size_factors[@]}"; do
      for target in "${!size_factors[@]}"; do
        printf '3\n%s\n%s\n%s\ny\n' "$((source + 1))" "${size_factors[$target]}" "$((target + 1))"
      done
    done
    printf '4\n'
  } | "$@" | tr -d '\r'
)
size_expected=$(
  for source in "${!size_factors[@]}"; do
    for target in "${!size_factors[@]}"; do
      # G12 uses scientific notation for the 13-digit TB factor.
      value="${size_factors[$source]}"
      [[ "$value" != 1000000000000 ]] || value=1E+12
      printf 'Converted size: %s %s\n' "$value" "${size_labels[$target]}"
    done
  done
)
diff -u <(printf '%s\n' "$size_expected") <(grep '^Converted size: ' <<< "$size_output")
test "$(grep -cF 'Would you like to perform another conversion?' <<< "$size_output")" -eq 25
grep -Fx 'Exiting program...' <<< "$size_output"

download=$(printf '2\n4\n10\n2\n100\ny\n2\n4\n1\n5\n125\ny\n2\n1\n0\n2\n100\ny\n2\n1\n1\n1\n8\ny\n4\n' | "$@" | tr -d '\r')
grep -Fx 'Estimated download time: 13m 20s' <<< "$download"
grep -Fx 'Estimated download time: 8s' <<< "$download"
grep -Fx 'Estimated download time: 0s' <<< "$download"
grep -Fx 'Estimated download time: Less than 1 second' <<< "$download"
grep -Fx 'Exiting program...' <<< "$download"

bad_new=$(printf '3\n99\n3\n2\n-1\n3\n2\n1\n99\n3\n5\n1e308\n1\n2\n99\n2\n4\n-1\n2\n4\n1\n99\n2\n4\n1\n2\n0\n2\n4\n1\n2\nNaN\n2\n5\n1e308\n1\n1\n4\n' | "$@" | tr -d '\r')
grep -Fx 'Invalid source unit.' <<< "$bad_new"
test "$(grep -cFx 'Invalid data size.' <<< "$bad_new")" -eq 2
grep -Fx 'Invalid target unit.' <<< "$bad_new"
grep -Fx 'Invalid conversion result.' <<< "$bad_new"
grep -Fx 'Invalid file-size unit.' <<< "$bad_new"
grep -Fx 'Invalid transfer rate unit.' <<< "$bad_new"
test "$(grep -cFx 'Invalid transfer rate. Enter a finite value greater than zero.' <<< "$bad_new")" -eq 2
grep -Fx 'Invalid download time. The result exceeds the supported range.' <<< "$bad_new"
grep -Fx 'Exiting program...' <<< "$bad_new"

# EOF at the menu and after each input step, including continuation.
for input in '' '1\n' '1\n2\n' '1\n2\n100\n' '1\n2\n100\n5\n' \
             '2\n' '2\n4\n' '2\n4\n10\n' '2\n4\n10\n2\n' '2\n4\n10\n2\n100\n' \
             '3\n' '3\n4\n' '3\n4\n1\n' '3\n4\n1\n3\n'; do
  eof_output=$(printf '%b' "$input" | "$@" | tr -d '\r')
  grep -Fx 'End of input reached. Exiting...' <<< "$eof_output"
done

echo 'All speed, data-size, download-time, validation and EOF smoke tests passed.'
