# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.0.0] - 2024-01-01

### Added
- Initial release
- Environment variables endpoint middleware
- Configurable filtering with include/exclude patterns
- Authorization support with customizable policies
- Automatic sensitive variable detection and hiding
- JSON response format with metadata
- Support for .NET 6, 7, and 8
- Comprehensive configuration options
- Extension methods for easy integration

### Security
- Sensitive variables are hidden by default
- Authorization required by default
- No environment variables are exposed without explicit configuration
