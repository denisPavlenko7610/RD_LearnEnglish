import argparse
import sys

from LocaleTransfer import format_progress, import_batch, load_batch


def main(arguments=None):
	parser = argparse.ArgumentParser()
	parser.add_argument('--lang', required=True)
	parser.add_argument('--batch', required=True)
	options = parser.parse_args(arguments)
	try:
		result = import_batch(load_batch(options.batch), options.lang)
		message = f'Imported {result["updated"]} translation(s). {format_progress(options.lang, result)}.'
		print(message)
		return 0
	except (OSError, ValueError) as exception:
		print(f'FAIL: {exception}', file=sys.stderr)
		return 1


if __name__ == '__main__':
	sys.exit(main())