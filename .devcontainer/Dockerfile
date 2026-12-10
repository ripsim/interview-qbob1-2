FROM mcr.microsoft.com/devcontainers/dotnet:1-10.0

# The base image has a Yarn package source with an expired signing key. With it, each
# "apt-get update" in a dev container feature fails. The workspace does not use Yarn.
RUN rm -f /etc/apt/sources.list.d/yarn.list
