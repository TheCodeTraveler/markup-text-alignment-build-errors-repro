#!/usr/bin/env bash
# Passes only when every bug leg fails with exactly its expected errors and the control leg builds.
# Extra arguments go to "dotnet build", for example -p:MarkupVersion=<version>.
set -u
export DOTNET_CLI_UI_LANGUAGE=en
cd "$(dirname "$0")" || exit 1

result=0

check() {
	local leg=$1 expected=$2
	shift 2
	rm -rf "legs/$leg/bin" "legs/$leg/obj"

	local log exit_code actual
	log=$(dotnet build "legs/$leg/$leg.csproj" -tl:off -nologo "$@" 2>&1)
	exit_code=$?

	# "generated" is a file the source generator wrote; "code" is a file of this repo.
	actual=$(printf '%s\n' "$log" | sed -nE \
		-e 's/.*TextAlignmentExtensionsGenerator[\\/].*\.g\.cs\([0-9,]+\): error ([A-Z]+[0-9]+).*/generated:\1/p' \
		-e 't' \
		-e "s/.*\.cs\([0-9,]+\): error (CS1061): '([A-Za-z0-9_]+)'.*/code:\1:\2/p" \
		-e 't' \
		-e 's/.*\.cs\([0-9,]+\): error ([A-Z]+[0-9]+).*/code:\1/p' \
		-e 't' \
		-e 's/.*warning (CS8785).*/warning:\1/p' \
		-e 's/.*error ([A-Z]+[0-9]+).*/other:\1/p' | LC_ALL=C sort -u | tr '\n' ' ')
	actual=${actual% }

	local should_fail=1
	[ -z "$expected" ] && should_fail=0

	if [ "$actual" = "$expected" ] && [ $((exit_code != 0)) -eq $should_fail ]; then
		echo "PASS $leg: ${expected:-builds}"
	else
		echo "FAIL $leg: expected '${expected:-builds}', got '${actual:-builds}' (exit $exit_code)"
		printf '%s\n' "$log" | tail -n 30
		result=1
	fi
}

check Control                "" "$@"
check Sealed                 "generated:CS0701" "$@"
check SameName               "code:CS1061:Badge code:CS1061:Label warning:CS8785" "$@"
check NoNamespace            "generated:CS0246 generated:CS0501 generated:CS0548 generated:CS1106" "$@"
check MauiNamespace          "generated:CS0234" "$@"
check PublicNestedInPublic   "generated:CS0234" "$@"
check PublicNestedInInternal "generated:CS0234" "$@"
check PrivateNested          "generated:CS0234" "$@"
check NestedInGeneric        "generated:CS0234" "$@"
check AlignmentGettersOnly   "generated:CS0200 generated:CS1061" "$@"
check GenericConstraint      "generated:CS0305 generated:CS0314" "$@"
check GenericCall            "code:CS0311" "$@"

exit $result
