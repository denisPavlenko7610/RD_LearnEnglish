import argparse
import sys
from pathlib import Path

from LocaleTransfer import dump_json, export_batch


def main(arguments=None):
	parser = argparse.ArgumentParser()
	parser.add_argument('--lang', required=True)
	parser.add_argument('--batch', type=int, default=1)
	parser.add_argument('--batch-size', type=int, default=50)
	parser.add_argument('--output', type=Path)
	options = parser.parse_args(arguments)
	try:
		contents = dump_json(export_batch(options.lang, options.batch, options.batch_size))
		if options.output:
			if options.output.exists():
				raise FileExistsError(f'Refusing to overwrite existing batch: {options.output}')
			options.output.parent.mkdir(parents=True, exist_ok=True)
			options.output.write_bytes(contents.encode('utf-8'))
		else:
			sys.stdout.write(contents)
		return 0
	except (OSError, ValueError) as exception:
		print(f'FAIL: {exception}', file=sys.stderr)
		return 1


if __name__ == '__main__':
	sys.exit(main())