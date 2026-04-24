#!/usr/bin/env python3

import argparse
from pathlib import Path
import re
import yaml


def load_yaml(path):
    with open(path, "r", encoding="utf-8") as file:
        return yaml.safe_load(file)


def safe_name(text):
    text = re.sub(r"[^a-zA-Zа-яА-Я0-9]+", "_", text)
    return text.strip("_")


def format_number(value):
    return str(value).replace(",", ".")


def generate_test_method(method, eq_class):
    method_name = method["name"]
    case_name = safe_name(eq_class["case"])
    inputs = eq_class["inputs"]
    expected = eq_class["expected"]

    a = format_number(inputs[0])
    b = format_number(inputs[1])

    if expected == "DivideByZeroException":
        return f"""
        [Test]
        [Description("Класс эквивалентности: {eq_class["case"]}")]
        public void {method_name}_{case_name}_Generated()
        {{
            // Arrange
            var calculator = new Calculator();

            // Act & Assert
            Assert.Throws<DivideByZeroException>(() => calculator.{method_name}({a}, {b}));
        }}
"""

    return f"""
        [Test]
        [Description("Класс эквивалентности: {eq_class["case"]}")]
        public void {method_name}_{case_name}_Generated()
        {{
            // Arrange
            var calculator = new Calculator();
            double expected = {format_number(expected)};

            // Act
            double actual = calculator.{method_name}({a}, {b});

            // Assert
            Assert.AreEqual(expected, actual);
        }}
"""


def generate_tests(spec, config):
    module = spec["module"]
    namespace = config.get("namespace", "Module.Tests")

    methods_code = []

    for method in spec["methods"]:
        for eq_class in method.get("equivalence_classes", []):
            methods_code.append(generate_test_method(method, eq_class))

    return f"""// =============================================================
// AUTO-GENERATED TESTS. DO NOT EDIT MANUALLY.
// Source: {config["spec_path"]}
// Generator: gen_tests.py
// =============================================================

using System;
using NUnit.Framework;
using Module.Core;

namespace {namespace}
{{
    [TestFixture]
    [Description("Автоматически сгенерированные тесты для {module}")]
    public class {module}GeneratedTests
    {{
{''.join(methods_code)}
    }}
}}
"""


def main():
    parser = argparse.ArgumentParser(description="Generate NUnit tests from YAML specification")
    parser.add_argument("--config", default="config.yaml")
    args = parser.parse_args()

    config = load_yaml(args.config)
    spec = load_yaml(config["spec_path"])

    output_dir = Path(config["output_dir"])
    output_dir.mkdir(parents=True, exist_ok=True)

    output_file = output_dir / f"{spec['module']}Tests.Generated.cs"
    output_file.write_text(generate_tests(spec, config), encoding="utf-8")

    test_count = sum(len(method.get("equivalence_classes", [])) for method in spec["methods"])

    print(f"[OK] Generated file: {output_file}")
    print(f"[OK] Methods covered: {len(spec['methods'])}")
    print(f"[OK] Tests generated: {test_count}")


if __name__ == "__main__":
    main()